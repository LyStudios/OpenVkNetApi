using System.Globalization;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi;
using OpenVkNetApi.Models;
using OpenVkNetApi.Models.Account;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Models.Audio;
using OpenVkNetApi.Models.Auth;
using OpenVkNetApi.Models.Batch;
using OpenVkNetApi.Models.Comments;
using OpenVkNetApi.Models.Docs;
using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Models.Gifts;
using OpenVkNetApi.Models.Groups;
using OpenVkNetApi.Models.Messages;
using OpenVkNetApi.Models.Notifications;
using OpenVkNetApi.Models.Ovk;
using OpenVkNetApi.Models.Photos;
using OpenVkNetApi.Models.RequestParameters.Account;
using OpenVkNetApi.Models.RequestParameters.Audio;
using OpenVkNetApi.Models.RequestParameters.Board;
using OpenVkNetApi.Models.RequestParameters.Friends;
using OpenVkNetApi.Models.RequestParameters.Likes;
using OpenVkNetApi.Models.RequestParameters.Messages;
using OpenVkNetApi.Models.RequestParameters.Newsfeed;
using OpenVkNetApi.Models.RequestParameters.Polls;
using OpenVkNetApi.Models.RequestParameters.Video;
using OpenVkNetApi.Models.RequestParameters.Wall;
using OpenVkNetApi.Models.Store;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Models.Video;
using OpenVkNetApi.Services;
using OpenVkNetApi.Utils;

await Run("late authorization cannot override newer credentials", async () =>
{
    var response = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
    using var client = new HttpClient(new Handler((_, _) => response.Task));
    var api = new OpenVkApi("https://first.invalid", client);

    var oldLogin = api.AuthorizeAsync("fixture", "fixture");
    api.SetBaseUrl("https://second.invalid");
    api.SetBaseUrl("https://first.invalid");
    api.SetAccessToken("current");
    response.SetResult(Json("""{"access_token":"stale","user_id":1}"""));
    await oldLogin;

    Check(api.AccessToken == "current", "The stale login replaced the current token.");
});

await Run("the latest authorization attempt controls the active token", async () =>
{
    var earlier = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
    var requests = 0;
    using var client = new HttpClient(new Handler((_, _) => ++requests == 1
        ? earlier.Task
        : Task.FromResult(Json("""{"access_token":"latest","user_id":2}"""))));
    var api = new OpenVkApi("https://test.invalid", client);

    var oldLogin = api.AuthorizeAsync("fixture", "fixture");
    await api.AuthorizeAsync("fixture", "fixture");
    earlier.SetResult(Json("""{"access_token":"earlier","user_id":1}"""));
    await oldLogin;

    Check(api.AccessToken == "latest", "The earlier login overwrote the latest successful login.");
});

await Run("raw JSON retains strings and parses independently of application settings", async () =>
{
    using var client = new HttpClient(new Handler((_, _) => Task.FromResult(
        Json("""{"response":{"value":"2026-02-03T04:05:06+03:00"}}"""))));
    var api = new OpenVkApi("https://test.invalid", client);
    var saved = JsonConvert.DefaultSettings;
    JsonConvert.DefaultSettings = () => throw new InvalidOperationException("Application settings called");
    try
    {
        var result = await api.CallRawAsync("users.get");
        var value = result["response"]["value"];
        Check(value.Type == JTokenType.String && (string)value == "2026-02-03T04:05:06+03:00",
            "The raw string changed during deserialization.");
    }
    finally
    {
        JsonConvert.DefaultSettings = saved;
    }
});

await Run("response JSON rejects excessive nesting and trailing objects", async () =>
{
    var bodies = new[]
    {
        "{\"response\":" + new string('[', 80) + "0" + new string(']', 80) + "}",
        """{"response":1} {"response":2}"""
    };

    foreach (var body in bodies)
    {
        using var client = new HttpClient(new Handler((_, _) => Task.FromResult(Json(body))));
        var api = new OpenVkApi("https://test.invalid", client);
        try
        {
            await api.CallRawAsync("users.get");
            throw new Exception("Invalid JSON was accepted.");
        }
        catch (JsonException)
        {
        }
    }
});

await Run("transient Long Poll failures preserve the cursor and v3 metadata", async () =>
{
    var serverLookups = 0;
    var cursors = new List<string>();
    using var client = new HttpClient(new Handler((request, _) =>
    {
        if (request.RequestUri.AbsolutePath == "/method/messages.getLongPollServer")
        {
            serverLookups++;
            return Task.FromResult(Json("""{"response":{"server":"https://test.invalid/nim","key":"fixture","ts":10}}"""));
        }

        cursors.Add(QueryValue(request.RequestUri, "ts"));
        return Task.FromResult(cursors.Count switch
        {
            1 => new HttpResponseMessage(HttpStatusCode.BadGateway),
            2 => Json("""{"updates":[]}"""),
            3 => Json("""
                {"ts":11,"updates":[[8,-9223372036854775808],[4,21,0,2000000001,1700000000,"","2026-02-03T04:05:06Z",{"from":"123"},17,{"minor_id":12}]]}
                """),
            _ => throw new Exception("Unexpected poll request.")
        });
    }));

    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");
    using var poll = new LongPollService(api, client);
    OpenVkNetApi.Models.Messages.Message received = null;
    poll.OnMessageNew += (_, evt) => { received = evt.Message; poll.Stop(); };
    await poll.StartAsync(timeout.Token);

    Check(serverLookups == 1 && cursors.SequenceEqual(new[] { "10", "10", "10" }),
        "Polling replaced or advanced the last good cursor after a failed response.");
    Check(received != null && received.FromId == 123 && received.ConversationMessageId == 12 &&
        received.RandomId == 17 && received.Text == "2026-02-03T04:05:06Z",
        "A malformed neighboring event prevented delivery, or v3 metadata was lost.");
});

await Run("Long Poll renews an expired key and accepts the replacement cursor", async () =>
{
    var serverLookups = 0;
    var requests = new List<string>();
    using var client = new HttpClient(new Handler((request, _) =>
    {
        if (request.RequestUri.AbsolutePath == "/method/messages.getLongPollServer")
            return Task.FromResult(++serverLookups == 1
                ? Json("""{"response":{"server":"https://test.invalid/nim","key":"first","ts":10}}""")
                : Json("""{"response":{"server":"https://test.invalid/nim","key":"second","ts":20}}"""));

        requests.Add(QueryValue(request.RequestUri, "key") + ":" + QueryValue(request.RequestUri, "ts"));
        return Task.FromResult(requests.Count switch
        {
            1 => Json("""{"failed":2}"""),
            2 => Json("""{"failed":1,"ts":21}"""),
            3 => Json("""{"ts":22,"updates":[[80,3]]}"""),
            _ => throw new Exception("Unexpected poll request.")
        });
    }));

    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");
    using var poll = new LongPollService(api, client);
    var unread = 0;
    poll.OnUnreadCountChanged += (_, evt) => { unread = evt.UnreadCount; poll.Stop(); };
    await poll.StartAsync(timeout.Token);

    Check(requests.SequenceEqual(new[] { "first:10", "second:20", "second:21" }) && unread == 3,
        "An expired key or replacement timestamp was handled incorrectly.");
});

await Run("VKScript can explicitly return null", async () =>
{
    using var client = new HttpClient(new Handler((_, _) => Task.FromResult(Json("""{"response":null}"""))));
    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    var value = await api.Execute.ExecuteAsync("return null;");
    var typedValue = await api.Execute.ExecuteAsync<string>("return null;");
    Check(value?.Type == JTokenType.Null && typedValue == null, "Explicit script null was lost.");
});

await Run("write calls are not retried on HTTP failure", async () =>
{
    var writes = 0;
    using var client = new HttpClient(new Handler((request, _) =>
    {
        Check(request.Method == HttpMethod.Post && request.RequestUri.AbsolutePath == "/method/wall.closeComments",
            "The write did not use the expected endpoint.");
        writes++;
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadGateway));
    }));
    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");
    try
    {
        await api.Wall.CloseCommentsAsync(1, 2);
        throw new Exception("The failed write returned success.");
    }
    catch (OvkApiException error) when (error.ErrorCode == 502)
    {
        Check(writes == 1, "The failed write was retried.");
    }
});

await Run("a nested API error keeps its code on an HTTP success response", async () =>
{
    using var client = new HttpClient(new Handler((_, _) => Task.FromResult(
        Json("""{"error":{"error_code":15,"error_msg":"Access denied"}}"""))));
    var api = new OpenVkApi("https://test.invalid", client);
    try
    {
        await api.CallRawAsync("users.get");
        throw new Exception("The nested API error was ignored.");
    }
    catch (OvkApiException error) when (error.ErrorCode == 15)
    {
        Check(error.Message == "Access denied", "The server error message changed.");
    }
});

await Run("default User-Agent is attached automatically and custom User-Agent is preserved", async () =>
{
    string seenDefault = null;
    using (var client = new HttpClient(new Handler((request, _) =>
    {
        seenDefault = request.Headers.UserAgent.ToString();
        return Task.FromResult(Json("""{"response":1}"""));
    })))
    {
        var api = new OpenVkApi("https://test.invalid/", client);
        api.SetAccessToken("fixture");
        await api.Wall.DeleteCommentAsync(10);
    }
    Check(!string.IsNullOrWhiteSpace(seenDefault) && seenDefault.StartsWith("OpenVkNetApi/", StringComparison.Ordinal),
        "Default User-Agent was not attached: " + seenDefault);

    string seenCustom = null;
    using (var client = new HttpClient(new Handler((request, _) =>
    {
        seenCustom = request.Headers.UserAgent.ToString();
        return Task.FromResult(Json("""{"response":1}"""));
    })))
    {
        client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "CustomApp/9.9");
        var api = new OpenVkApi("https://test.invalid", client);
        api.SetAccessToken("fixture");
        await api.Wall.DeleteCommentAsync(10);
    }
    Check(seenCustom == "CustomApp/9.9", "Custom User-Agent was overwritten or duplicated: " + seenCustom);
});

await Run("chunked POST encoding handles payloads over 65519 chars, surrogate boundaries, and empty bodies", async () =>
{
    // Put a UTF-16 surrogate pair right across the 32766-char chunk boundary.
    var payload = new string('a', 32765) + "\U0001F680" + new string('b', 40000);
    string receivedForm = null;
    string contentType = null;
    using (var client = new HttpClient(new Handler(async (request, _) =>
    {
        contentType = request.Content?.Headers?.ContentType?.MediaType;
        receivedForm = request.Content == null ? null : await request.Content.ReadAsStringAsync();
        return Json("""{"response":42}""");
    })))
    {
        var api = new OpenVkApi("https://test.invalid", client);
        api.SetAccessToken("fixture");
        var value = await api.Execute.ExecuteAsync<int>(payload);
        Check(value == 42, "Large execute POST did not return expected value.");
    }

    Check(contentType == "application/x-www-form-urlencoded", "Unexpected POST media type: " + contentType);
    var parsed = ParseForm(receivedForm);
    Check(parsed["code"] == payload, "Chunked POST form encoding corrupted payload or surrogate pair.");

    // Empty POST body must still carry form content to avoid HTTP 411.
    bool hadContent = false;
    using (var client = new HttpClient(new Handler((request, _) =>
    {
        hadContent = request.Content != null;
        return Task.FromResult(Json("""{"response":1}"""));
    })))
    {
        var api = new OpenVkApi(null, client);
        api.SetBaseUrl(" https://test.invalid/ ");
        await api.CallRawAsync("ovk.version", useGet: false);
    }
    Check(hadContent, "Empty POST request omitted HttpContent.");
});

await Run("boolean parameters serialize as 1/0, write endpoints use POST, and explicit empty strings are preserved", async () =>
{
    var calls = new List<(HttpMethod Method, string Path, Dictionary<string, string> Form)>();
    using var client = new HttpClient(new Handler(async (request, _) =>
    {
        var data = request.Method == HttpMethod.Post
            ? ParseForm(await request.Content.ReadAsStringAsync())
            : ParseQuery(request.RequestUri);
        calls.Add((request.Method, request.RequestUri.AbsolutePath, data));
        if (request.RequestUri.AbsolutePath == "/method/likes.getList")
            return Json(data["extended"] == "1"
                ? """{"response":{"count":1,"items":[{"id":2,"first_name":"Alice","last_name":"T"}]}}"""
                : """{"response":{"count":1,"items":[2]}}""");
        if (request.RequestUri.AbsolutePath == "/method/account.saveInterestsInfo")
            return Json("""{"response":{"changed":1}}""");
        return Json("""{"response":1}""");
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    // RequestParams.FromObject(null) must not throw.
    Check(RequestParams.FromObject(null).Count == 0, "RequestParams.FromObject(null) was not empty.");

    var boardDict = RequestParams.FromObject(new BoardAddTopicParams { GroupId = 1, Title = "T", Text = "B", FromGroup = false });
    Check(boardDict["from_group"] == "0", "BoardAddTopicParams.FromGroup serialized as " + boardDict["from_group"]);
    var boardTopicsDict = RequestParams.FromObject(new BoardGetTopicsParams { GroupId = 1, Extended = true, Preview = false });
    Check(boardTopicsDict["extended"] == "1" && boardTopicsDict["preview"] == "0", "BoardGetTopicsParams bool format failed.");
    var boardCommentsDict = RequestParams.FromObject(new BoardGetCommentsParams { GroupId = 1, TopicId = 2, NeedLikes = true, Extended = false });
    Check(boardCommentsDict["need_likes"] == "1" && boardCommentsDict["extended"] == "0", "BoardGetCommentsParams bool format failed.");
    var videoDict = RequestParams.FromObject(new VideoSearchParams { Q = "x", Extended = true });
    Check(videoDict["extended"] == "1", "VideoSearchParams.Extended bool format failed.");

    var likesParams = new LikesGetListParams { Type = "post", OwnerId = 2, ItemId = 10, SkipOwn = true };
    var ids = await api.Likes.GetListAsync(likesParams);
    var users = await api.Likes.GetListExtendedAsync(likesParams);
    Check(ids.Items.SequenceEqual(new[] { 2 }) && users.Items.Count == 1 && users.Items[0].FirstName == "Alice",
        "Likes.GetListAsync / GetListExtendedAsync failed.");

    await api.Status.SetAsync("");
    await api.Account.SaveInterestsInfoAsync(new SaveInterestsInfoParams { About = "" });
    await api.Account.SetOnlineAsync();
    await api.Audio.DeleteAlbumAsync(5);

    var statusCall = calls.Single(c => c.Path == "/method/status.set");
    Check(statusCall.Method == HttpMethod.Post && statusCall.Form.ContainsKey("text") && statusCall.Form["text"] == "",
        "status.set('') did not preserve empty text parameter.");
    var interestsCall = calls.Single(c => c.Path == "/method/account.saveInterestsInfo");
    Check(interestsCall.Method == HttpMethod.Post && interestsCall.Form.ContainsKey("about") && interestsCall.Form["about"] == "",
        "account.saveInterestsInfo did not use POST or dropped empty about.");
    Check(calls.Single(c => c.Path == "/method/account.setOnline").Method == HttpMethod.Post, "account.setOnline did not use POST.");
    Check(calls.Single(c => c.Path == "/method/audio.deleteAlbum").Method == HttpMethod.Post, "audio.deleteAlbum did not use POST.");
});

await Run("culture invariance under ru-RU and tr-TR plus EnumHelper flags edge cases", async () =>
{
    var originalCulture = CultureInfo.CurrentCulture;
    var originalUiCulture = CultureInfo.CurrentUICulture;
    try
    {
        CultureInfo.CurrentCulture = new CultureInfo("ru-RU");
        CultureInfo.CurrentUICulture = new CultureInfo("ru-RU");

        var wallParams = RequestParams.FromObject(new WallPostParams { Message = "hi", Lat = 55.75f, Long = 37.61f });
        Check(wallParams["lat"] == "55.75" && wallParams["long"] == "37.61",
            $"ru-RU formatted floats with comma: lat={wallParams["lat"]} long={wallParams["long"]}");

        Dictionary<string, string> tagForm = null;
        using (var client = new HttpClient(new Handler(async (request, _) =>
        {
            tagForm = ParseForm(await request.Content.ReadAsStringAsync());
            return Json("""{"response":1}""");
        })))
        {
            var api = new OpenVkApi("https://test.invalid", client);
            api.SetAccessToken("fixture");
            await api.Photos.PutTagAsync(2, photoId: 10, uid: 3, x: 10.5f, y: 20.5f, x2: 50.5f, y2: 60.5f);
        }
        Check(tagForm["x"] == "10.5" && tagForm["y2"] == "60.5", "Photos.PutTagAsync leaked ru-RU decimal comma.");

        CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
        CultureInfo.CurrentUICulture = new CultureInfo("tr-TR");

        var fieldsStr = EnumHelper.GetEnumFlagsDescription(UserFields.IsDead | UserFields.OnlineInfo);
        Check(fieldsStr == "is_dead,online_info", "Turkish culture corrupted UserFields: " + fieldsStr);
        Check(AllowAnonymousAttribute.IsAnonymous("Internal.GetNotifications"),
            "Turkish culture broke AllowAnonymousAttribute lookup.");
        Check(EnumHelper.GetEnumFlagsDescription((Enum)null) == string.Empty, "EnumHelper(null) was not empty.");
        Check(EnumHelper.GetEnumFlagsDescription(TestUlongFlags.High | TestUlongFlags.Low) == "low,high",
            "EnumHelper failed on ulong-backed flags enum.");
        Check(RequestParams.FromObject(new EnumProbe { Mode = TestNonFlagsEnum.Second })["mode"] == "Second",
            "RequestParams mis-parsed non-Flags enum as bitmask.");
    }
    finally
    {
        CultureInfo.CurrentCulture = originalCulture;
        CultureInfo.CurrentUICulture = originalUiCulture;
    }
});

await Run("custom JSON converters survive PHP quirks and serialize without stack overflow", async () =>
{
    var broadcastUser = JsonConvert.DeserializeObject<BroadcastItem>("""{"id":2,"first_name":"Alice","last_name":"T"}""");
    var broadcastGroup = JsonConvert.DeserializeObject<BroadcastItem>("""{"id":1,"name":"Test Group"}""");
    var broadcastFalse = JsonConvert.DeserializeObject<BroadcastItem>("false");
    Check(broadcastUser is BroadcastUser && broadcastGroup is BroadcastGroup && broadcastFalse == null,
        "BroadcastItemConverter failed on valid or boolean inputs.");
    var serializedBroadcast = JsonConvert.SerializeObject(broadcastGroup);
    Check(serializedBroadcast.Contains("\"Test Group\""), "BroadcastItem serialization failed.");

    var keysObj = JsonConvert.DeserializeObject<AudioKeys>("""{"k":"v"}""");
    var keysEmpty = JsonConvert.DeserializeObject<AudioKeys>("[]");
    var keysFalse = JsonConvert.DeserializeObject<AudioKeys>("false");
    Check(keysObj != null && keysObj.Properties.ContainsKey("k") && keysEmpty == null && keysFalse == null,
        "AudioKeysConverter failed.");
    Check(JsonConvert.SerializeObject(keysObj).Contains("\"k\""), "AudioKeys serialization failed.");

    var videoWithNestedArray = JsonConvert.DeserializeObject<Video>("""{"id":7,"files":[[]],"title":"AfterNested"}""");
    Check(videoWithNestedArray.Id == 7 && videoWithNestedArray.Files == null && videoWithNestedArray.Title == "AfterNested",
        "VideoFilesConverter corrupted reader stream on nested array [[]].");
    var videoFull = JsonConvert.DeserializeObject<Video>("""
        {"id":8,"files":{"external":"https://ex.invalid/e","mp4_240":"u240","mp4_360":"u360","mp4_480":"u480","mp4_720":"u720","mp4_1080":"u1080","hls":"uhls"}}
        """);
    Check(videoFull.Files.External == "https://ex.invalid/e" && videoFull.Files.Mp4240 == "u240" &&
        videoFull.Files.Mp4360 == "u360" && videoFull.Files.Mp4480 == "u480" &&
        videoFull.Files.Mp4720 == "u720" && videoFull.Files.Mp41080 == "u1080" && videoFull.Files.Hls == "uhls",
        "VideoFilesConverter missed quality fields.");

    var boolProbe = JsonConvert.DeserializeObject<BoolProbe>("""{"a":[],"b":{},"c":"1","d":0,"after":"ok"}""");
    Check(boolProbe.A == null && boolProbe.B == false && boolProbe.C && !boolProbe.D && boolProbe.After == "ok",
        "BoolToIntConverter corrupted stream or mis-parsed values.");

    var msgAttachments = JsonConvert.DeserializeObject<Message>("""
        {"id":1,"attachments":{"type":"photo","photo":{"id":9,"owner_id":2}}}
        """);
    Check(msgAttachments.Attachments != null && msgAttachments.Attachments.Count == 1 &&
        (msgAttachments.Attachments[0] as PhotoAttachment)?.Photo?.Id == 9,
        "AttachmentJsonConverter failed to wrap single object into List<Attachment>.");

    var messyAttachments = JsonConvert.DeserializeObject<Message>("""
        {"id":2,"attachments":[false,null,{"type":"photo","photo":false},{"type":"sticker","sticker":{"sticker_id":807001}}]}
        """);
    Check(messyAttachments.Attachments != null && messyAttachments.Attachments.Count == 2 &&
        (messyAttachments.Attachments[1] as StickerAttachment)?.StickerId == 807001,
        "AttachmentJsonConverter failed on malformed PHP attachment entries.");
});

await Run("MessageBuilder routes ToUser, ToPeer(-1), and AddPhoto via saveMessagesPhoto without duplicating retries", async () =>
{
    var sentForms = new List<Dictionary<string, string>>();
    var uploadCalls = new List<string>();
    var failFirstSend = true;
    using var client = new HttpClient(new Handler(async (request, _) =>
    {
        var path = request.RequestUri.AbsolutePath;
        if (path == "/method/photos.getMessagesUploadServer")
        {
            uploadCalls.Add(path);
            return Json("""{"response":{"upload_url":"/upload/msg-photo"}}""");
        }
        if (path == "/upload/msg-photo")
        {
            uploadCalls.Add(path);
            return Json("""{"photo":"p_data","hash":"h_data","server":"1"}""");
        }
        if (path == "/method/photos.saveMessagesPhoto")
        {
            uploadCalls.Add(path);
            return Json("""{"response":[{"id":55,"owner_id":2,"access_key":"abc123"}]}""");
        }
        if (path == "/method/messages.send")
        {
            var form = ParseForm(await request.Content.ReadAsStringAsync());
            sentForms.Add(form);
            if (failFirstSend && form.ContainsKey("attachment"))
            {
                failFirstSend = false;
                return new HttpResponseMessage(HttpStatusCode.InternalServerError);
            }
            return Json("""{"response":101}""");
        }
        throw new Exception("Unexpected path: " + path);
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    await api.Messages.CreateBuilder().ToUser(3).WithText("hi user").SendAsync();
    Check(sentForms[0]["user_id"] == "3" && !sentForms[0].ContainsKey("peer_id"),
        "ToUser leaked peer_id (previously -1) into messages.send.");

    await api.Messages.CreateBuilder().ToPeer(-1).WithText("hi group").SendAsync();
    Check(sentForms[1]["peer_id"] == "-1", "ToPeer(-1) failed to send community peer_id.");

    using var ms = new MemoryStream(new byte[] { 1, 2, 3, 4 });
    var builder = api.Messages.CreateBuilder().ToUser(3).WithText("with photo").AddPhoto(ms, "a\"b\r\nc.png");
    try
    {
        await builder.SendAsync();
        throw new Exception("Expected simulated 500 on first send.");
    }
    catch (OvkApiException) { }

    await builder.SendAsync();
    Check(uploadCalls.Count == 3 &&
        uploadCalls.Contains("/method/photos.getMessagesUploadServer") && uploadCalls.Contains("/method/photos.saveMessagesPhoto"),
        "MessageBuilder.AddPhoto did not use messages photo upload pipeline exactly once across retry.");
    Check(sentForms.Last()["attachment"] == "photo2_55_abc123",
        "Attachment was corrupted or duplicated on retry: " + sentForms.Last()["attachment"]);
});

await Run("Photos upload handles error JSON, filename sanitization, and DeleteCommentAsync routes to wall.deleteComment", async () =>
{
    string seenPath = null;
    string seenBody = null;
    using var client = new HttpClient(new Handler(async (request, _) =>
    {
        seenPath = request.RequestUri.AbsolutePath;
        if (seenPath == "/method/photos.getMessagesUploadServer")
            return Json("""{"response":{"upload_url":"//upload.invalid/up"}}""");
        if (request.RequestUri.Host == "upload.invalid")
        {
            seenBody = await request.Content.ReadAsStringAsync();
            return new HttpResponseMessage((HttpStatusCode)507)
            {
                Content = new StringContent("""{"error":{"error_code":507,"error_msg":"Storage full"}}""", Encoding.UTF8, "application/json")
            };
        }
        return Json("""{"response":1}""");
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    using (var ms = new MemoryStream(new byte[] { 9, 8, 7 }))
    {
        try
        {
            await api.Photos.UploadMessagesPhotoAsync(ms, "bad\"\r\nname.jpg");
            throw new Exception("Expected HTTP 507 upload error.");
        }
        catch (OvkApiException err) when (err.ErrorCode == 507 && err.Message == "Storage full")
        {
        }
    }
    Check(seenBody != null && !seenBody.Contains("bad\"\r\n"), "Upload filename was not sanitized.");

    var deleted = await api.Photos.DeleteCommentAsync(77, ownerId: 2);
    Check(deleted == 1 && seenPath == "/method/wall.deleteComment",
        "Photos.DeleteCommentAsync did not route to wall.deleteComment (saw " + seenPath + ").");
});

await Run("heterogeneous wire shapes normalize cleanly across Messages, Friends, Newsfeed, Wall, Batch, and Store", async () =>
{
    Dictionary<string, string> lastForm = null;
    using var client = new HttpClient(new Handler(async (request, _) =>
    {
        lastForm = request.Method == HttpMethod.Post
            ? ParseForm(await request.Content.ReadAsStringAsync())
            : ParseQuery(request.RequestUri);
        return request.RequestUri.AbsolutePath switch
        {
            "/method/messages.getChat" => Json("""{"response":{"id":5,"title":"Chat","admin_id":2,"users":[{"id":2,"first_name":"Alice"},{"id":3,"first_name":"Bob"}]}}"""),
            "/method/messages.getChatUsers" => Json("""{"response":[2,3]}"""),
            "/method/messages.send" => Json(lastForm.ContainsKey("peer_ids") || lastForm.ContainsKey("user_ids")
                ? """{"response":[{"peer_id":3,"message_id":99}]}"""
                : """{"response":88}"""),
            "/method/messages.deleteChatPhoto" => Json("""{"response":{"message_id":12,"chat":{"id":5,"title":"Chat"}}}"""),
            "/method/messages.getHistory" => Json("""{"response":{"count":1,"items":[{"id":10,"global_id":10,"peer_id":3,"from_id":3,"date":1700000000,"text":"reply","has_fwd_messages":true,"deleted_by_admin":0,"read_by":[2,3],"reply_message":{"id":9,"peer_id":3,"from_id":2,"date":1700000000,"text":"orig"},"action":{"type":"chat_title_update","text":"New"}}]}}"""),
            "/method/messages.getRecommendedFolders" => Json("""{"response":{"items":[{"name":"Unread"}]}}"""),
            "/method/messages.getDiffContent" => Json("""{"response":{"messages":[],"profiles":[]}}"""),
            "/method/friends.get" => Json("""{"response":{"count":2,"items":[3,4]}}"""),
            "/method/friends.getMutual" => Json("""{"response":{"target_uid":3,"common_friends":[4],"common_count":1,"meta":"ignore"}}"""),
            "/method/newsfeed.getBanned" => Json("""{"response":{"groups":[-1],"members":[4]}}"""),
            "/method/wall.getNearby" => Json("""{"response":[{"message":"Hi","url":"/wall2_1","created":"now","owner":{"name":"Alice","verified":true},"geo":{"lat":"55.75","lng":"37.61","name":"Moscow"},"distance":0.12}]}"""),
            "/method/batch.call" => Json("""{"response":{"responses":[{"id":"a","response":1}]}}"""),
            "/method/store.getStickersKeywords" => Json("""{"response":{"count":1,"dictionary":[{"words":["hi"],"user_stickers":[{"id":101,"sticker_id":101}]}]}}"""),
            _ => throw new Exception("Unexpected path: " + request.RequestUri.AbsolutePath)
        };
    }));

    var savedSettings = JsonConvert.DefaultSettings;
    JsonConvert.DefaultSettings = () => throw new InvalidOperationException("Application DefaultSettings invoked");
    try
    {
        var api = new OpenVkApi("https://test.invalid", client);
        api.SetAccessToken("fixture");

        var chat = await api.Messages.GetChatAsync(5, fields: UserFields.Photo50);
        Check(chat.Users.SequenceEqual(new long[] { 2, 3 }) && chat.UserProfiles.Count == 2 && chat.UserProfiles[0].FirstName == "Alice",
            "Chat with User objects failed.");

        var chatUsers = await api.Messages.GetChatUsersAsync(5);
        Check(chatUsers.Count == 2 && chatUsers[0].Id == 2 && chatUsers[1].Id == 3, "GetChatUsersAsync int array failed.");

        var sendPeers = await api.Messages.SendToPeersAsync(new long[] { 3 }, new MessagesSendParams { PeerId = 999, UserId = 999, Message = "hi" });
        Check(sendPeers.Count == 1 && sendPeers[0].MessageId == 99 && !lastForm.ContainsKey("peer_id") && !lastForm.ContainsKey("user_id"),
            "SendToPeersAsync failed to strip conflicting recipient keys.");

        var sendMultiIds = await api.Messages.SendAsync(new MessagesSendParams { UserIds = "3", Message = "hi" });
        Check(sendMultiIds.SequenceEqual(new long[] { 99 }), "SendAsync failed on peer_ids object array.");

        await api.Messages.DeleteChatPhotoAsync(5);
        Check(!lastForm.ContainsKey("deleteChatPhoto"), "DeleteChatPhotoAsync sent bogus deleteChatPhoto parameter.");

        var history = await api.Messages.GetHistoryAsync(new MessagesGetHistoryParams { PeerId = 3 });
        var msg = history.Items[0];
        Check(msg.GlobalId == 10 && msg.HasForwardMessages == true && msg.DeletedByAdmin == 0 &&
            msg.ReadBy.SequenceEqual(new long[] { 2, 3 }) && msg.ReplyMessage?.Id == 9 && (string)msg.Action["type"] == "chat_title_update",
            "Message metadata fields were lost.");

        Check((await api.Messages.GetRecommendedFoldersAsync()).Count == 1, "GetRecommendedFoldersAsync failed.");
        Check(await api.Messages.GetDiffContentAsync() != null, "GetDiffContentAsync failed.");

        var friends = await api.Friends.GetAsync(new FriendsGetParams { UserId = 2 });
        Check(friends.Items.Count == 2 && friends.Items[0].Id == 3, "Friends.GetAsync int ID normalization failed.");

        var mutual = await api.Friends.GetMutualAsync(new[] { 3 });
        Check(mutual.Count == 1 && mutual[0].TargetUid == 3 && mutual[0].CommonFriends.SequenceEqual(new[] { 4 }),
            "Friends.GetMutualAsync single-object handling failed.");

        var banned = await api.Newsfeed.GetBannedAsync(new NewsfeedGetBannedParams { Extended = false });
        Check(banned.Groups.Count == 1 && banned.Groups[0].Id == 1 && banned.Groups[0].RealId == -1 && banned.GroupIds.SequenceEqual(new[] { -1 }),
            "Newsfeed.GetBannedAsync negative group ID handling failed.");

        var nearbyLegacy = await api.Wall.GetNearbyAsync(2, 1);
        var nearbyTyped = await api.Wall.GetNearbyPostsAsync(2, 1);
        Check(nearbyLegacy.Count == 1 && nearbyLegacy.NearbyPosts.Count == 1 && nearbyLegacy.NearbyPosts[0].Geo.Lat == "55.75" &&
            nearbyTyped.Count == 1 && nearbyTyped[0].Owner.Name == "Alice",
            "Wall.GetNearbyAsync / GetNearbyPostsAsync array handling failed.");

        var batch = await api.Batch.CallAsync(new[] { new BatchRequest { Id = "a", Method = "users.get" } });
        Check(batch.Count == 1 && batch[0].Id == "a", "Batch.CallAsync failed under throwing DefaultSettings.");

        var pollParams = RequestParams.FromObject(new PollsCreateParams { Question = "Q", Answers = new List<string> { "A", "B" } });
        Check(pollParams["add_answers"] == """["A","B"]""", "PollsCreateParams serialization failed under throwing DefaultSettings.");

        var kw = await api.Store.GetStickersKeywordsAsync();
        Check(kw.Dictionary.Count == 1, "StickersKeywords failed under throwing DefaultSettings.");
    }
    finally
    {
        JsonConvert.DefaultSettings = savedSettings;
    }
});

await Run("LongPollService normalizes event 51 peerId/chatId, rejects null api, and stops cleanly without OnError", async () =>
{
    try
    {
        _ = new LongPollService(null);
        throw new Exception("LongPollService accepted null api.");
    }
    catch (ArgumentNullException) { }

    var chatChanges = new List<(long ChatId, long PeerId)>();
    string seenError = null;
    using var client = new HttpClient(new Handler((request, ct) =>
    {
        if (request.RequestUri.AbsolutePath == "/method/messages.getLongPollServer")
            return Task.FromResult(Json("""{"response":{"server":"https://test.invalid/nim","key":"k","ts":1}}"""));

        if (chatChanges.Count == 0)
            return Task.FromResult(Json("""{"ts":2,"updates":[[51,1,0],[51,2000000007,1]]}"""));

        // Block until cancelled to test clean Stop() without spurious OnError.
        var tcs = new TaskCompletionSource<HttpResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
        ct.Register(() => tcs.TrySetCanceled(ct));
        return tcs.Task;
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");
    using var lp = new LongPollService(api, client);
    lp.OnError += (_, e) => seenError = e.ErrorMessage;
    lp.OnChatChanged += (_, e) =>
    {
        chatChanges.Add((e.ChatId, e.PeerId));
        if (chatChanges.Count == 2)
            lp.Stop();
    };

    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
    await lp.StartAsync(timeout.Token);

    Check(chatChanges.Count == 2 &&
        chatChanges[0] == (1, 2000000001) &&
        chatChanges[1] == (7, 2000000007),
        "Event 51 normalization failed.");
    Check(seenError == null, "Clean LongPoll Stop() triggered OnError: " + seenError);
});

await Run("Post, CommentsInfo, and Attachment models handle OpenVK copyright objects, bare int comments, and wall/gift/note/unviewable-sticker attachments", async () =>
{
    var postWithObjCopyright = JsonConvert.DeserializeObject<Post>("""
        {
          "id": 10,
          "from_id": 2,
          "owner_id": 2,
          "to_id": 2,
          "date": 1700000000,
          "text": "hello",
          "can_edit": 1,
          "is_pinned": 0,
          "views": { "count": 42 },
          "copyright": { "id": 5, "link": "https://example.org/src", "name": "Example", "type": "external" },
          "comments": { "count": 2, "can_post": 1, "list": [{ "id": 100, "from_id": 3, "text": "nice" }] },
          "attachments": [
            { "type": "wall", "wall": { "id": 99, "owner_id": -1, "from_id": -1, "text": "inner", "author_name": "Club" } },
            { "type": "gift", "gift": { "id": 7, "from_id": 3, "message": "enjoy", "gift": { "id": 70, "thumb_256": "https://ex/g.png", "stickers_product_id": 11 } } },
            { "id": 55, "nid": 55, "owner_id": 2, "title": "Bare Note", "text": "body" },
            { "type": "sticker", "sticker": [] }
          ]
        }
        """);
    Check(postWithObjCopyright.ToId == 2 && postWithObjCopyright.CanEdit == true && postWithObjCopyright.IsPinned == false,
        "Post bool/to_id fields failed.");
    Check(postWithObjCopyright.Views?.Count == 42, "Post.Views failed.");
    Check(postWithObjCopyright.CopyrightInfo?.Link == "https://example.org/src" &&
        postWithObjCopyright.CopyrightInfo?.Type == "external" &&
        postWithObjCopyright.Copyright == "https://example.org/src",
        "Post object copyright deserialization failed.");
    Check(postWithObjCopyright.Comments?.Count == 2 && postWithObjCopyright.Comments?.CanPost == true &&
        postWithObjCopyright.Comments?.List?.Count == 1 && postWithObjCopyright.Comments.List[0].Text == "nice",
        "CommentsInfo with list failed.");
    Check(postWithObjCopyright.Attachments?.Count == 4 &&
        (postWithObjCopyright.Attachments[0] as WallAttachment)?.Wall?.AuthorName == "Club" &&
        (postWithObjCopyright.Attachments[1] as GiftAttachment)?.Gift?.Gift?.StickersProductId == 11 &&
        (postWithObjCopyright.Attachments[2] as NoteAttachment)?.Note?.Title == "Bare Note" &&
        postWithObjCopyright.Attachments[3] is StickerAttachment sa && sa.Sticker == null,
        "AttachmentJsonConverter wall/gift/bare-note/empty-sticker handling failed.");

    var legacyPost = JsonConvert.DeserializeObject<Post>("""
        {"id":11,"copyright":"https://legacy.invalid","comments":7}
        """);
    Check(legacyPost.Copyright == "https://legacy.invalid" && legacyPost.CopyrightInfo?.Link == "https://legacy.invalid",
        "Post legacy string copyright failed.");
    Check(legacyPost.Comments?.Count == 7, "CommentsInfoConverter bare integer handling failed.");
    await Task.CompletedTask;
});

await Run("Users, Groups, Account, Photos, and Comments models normalize deactivated booleans, fractional votes, PhotoLikes.count, and NoteComment.message", async () =>
{
    var activeUser = JsonConvert.DeserializeObject<User>("""
        {
          "user_id": 2,
          "first_name": "Alice",
          "last_name": "Test",
          "first_name_nom": "Алиса",
          "last_name_abl": "Тест",
          "deactivated": false,
          "country": { "id": 1, "title": "Russia" },
          "can_see_audio": 1,
          "is_friend": 1,
          "is_verified": true,
          "counters": { "mutual_friends": 3, "user_photos": 4, "albums": 2, "followers": 10, "gifts": 1 }
        }
        """);
    Check(activeUser.Id == 2 && activeUser.Deactivated == null && activeUser.FirstNameNom == "Алиса" &&
        activeUser.Country?.Title == "Russia" && activeUser.CanSeeAudio == true && activeUser.IsFriend == true &&
        activeUser.Counters?.MutualFriends == 3 && activeUser.Counters?.Gifts == 1,
        "Active User deserialization or DeactivatedConverter failed.");

    var bannedUser = JsonConvert.DeserializeObject<User>("""{"id":3,"deactivated":"banned"}""");
    var boolTrueUser = JsonConvert.DeserializeObject<User>("""{"id":4,"deactivated":true}""");
    Check(bannedUser.Deactivated == "banned" && boolTrueUser.Deactivated == "deactivated",
        "DeactivatedConverter string/true handling failed.");

    var group = JsonConvert.DeserializeObject<Group>("""
        {"gid":5,"name":"G","deactivated":false,"is_admin":1,"can_message":1,"counters":{"photos":2,"videos":3,"audios":4,"topics":5}}
        """);
    Check(group.Id == 5 && group.Deactivated == null && group.IsAdmin == true && group.CanMessage == true &&
        group.Counters?.Topics == 5,
        "Group fields/gid/DeactivatedConverter failed.");

    var balance = JsonConvert.DeserializeObject<AccountBalance>("""{"votes":12.75}""");
    Check(Math.Abs(balance.ExactVotes - 12.75) < 0.0001 && balance.Votes == 12,
        "AccountBalance fractional votes deserialization failed.");

    var photo = JsonConvert.DeserializeObject<Photo>("""
        {"id":9,"owner_id":2,"likes":{"user_likes":1,"count":15},"tags":{"count":3},"sizes":[{"type":"x","src":"https://ex/p.jpg","width":100,"height":80}]}
        """);
    Check(photo.Likes?.Count == 15 && photo.Likes?.Likes == 15 && photo.Likes?.UserLikes == true &&
        photo.Tags?.Count == 3 && photo.Sizes?[0].Src == "https://ex/p.jpg",
        "Photo / PhotoLikes.count / PhotoSize.src failed.");

    var noteComment = JsonConvert.DeserializeObject<NoteComment>("""
        {"id":1,"uid":2,"nid":3,"oid":2,"date":1700000000,"message":"note body"}
        """);
    Check(noteComment.Message == "note body" && noteComment.Text == "note body",
        "NoteComment.message synchronization failed.");

    var userFieldsStr = EnumHelper.GetEnumFlagsDescription(UserFields.Country | UserFields.Relation | UserFields.CanSeeAudio | UserFields.IsFriend);
    Check(userFieldsStr == "country,relation,can_see_audio,is_friend", "New UserFields flags failed: " + userFieldsStr);
    await Task.CompletedTask;
});

await Run("Audio, Video, Docs, Store, Auth, Ovk, and Notifications models capture all fields and normalize audio.restore", async () =>
{
    using var client = new HttpClient(new Handler((request, _) =>
    {
        if (request.RequestUri.AbsolutePath == "/method/audio.restore")
            return Task.FromResult(Json("""
                {"response":{"id":5,"oid":2,"owner_id":2,"global_id":500,"artist":"Band","performer":"Band","title":"Song","explicit":true,"lyrics_id":99}}
                """));
        throw new Exception("Unexpected path: " + request.RequestUri.AbsolutePath);
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    var restored = await api.Audio.RestoreAsync(new AudioRestoreParams { AudioId = 5, OwnerId = 2 });
    Check(restored.Count == 1 && restored.Items.Count == 1 && restored.Items[0].GlobalId == 500 &&
        restored.Items[0].Explicit && restored.Items[0].Performer == "Band" && restored.Items[0].Oid == 2,
        "Audio.RestoreAsync single-object normalization or Audio fields failed.");

    var broadcastGroup = JsonConvert.DeserializeObject<BroadcastItem>("""
        {"id":7,"name":"Music Club","is_member":1,"is_admin":1,"deactivated":false,"can_message":1}
        """) as BroadcastGroup;
    Check(broadcastGroup != null && broadcastGroup.IsMember == true && broadcastGroup.IsAdmin == true &&
        broadcastGroup.Deactivated == null && broadcastGroup.CanMessage == true,
        "BroadcastGroup extended fields failed.");

    var video = JsonConvert.DeserializeObject<Video>("""{"id":3,"vid":3,"access_key":"ak1","thumbnail":"https://ex/t.jpg","link":"https://ex/v"}""");
    var doc = JsonConvert.DeserializeObject<Doc>("""{"id":4,"did":4,"owner_id":2,"true_owner_id":9}""");
    Check(video.AccessKey == "ak1" && video.Vid == 3 && doc.TrueOwnerId == 9 && doc.Did == 4,
        "Video/Doc new fields failed.");

    var stockItem = JsonConvert.DeserializeObject<StoreProduct>("""
        {"product":{"id":10,"type":"stickers","title":"Pack","previews":[{"url":"https://ex/p.png","width":128,"height":128}]},"can_purchase":1,"free":1,"is_new":0}
        """);
    Check(stockItem.Product?.Id == 10 && stockItem.Product?.Previews?.Count == 1 && stockItem.CanPurchase == 1 && stockItem.Free == 1,
        "StoreProduct getStockItems wrapper fields failed.");

    var exchange = JsonConvert.DeserializeObject<ExchangeTokenResult>("""
        {"users_exchange_tokens":[{"user_id":2,"common_token":"tok123","tier_tokens":{"1":"t1"}}]}
        """);
    Check(exchange.Token == "tok123" && exchange.UsersExchangeTokens?.Count == 1 && exchange.UsersExchangeTokens[0].UserId == 2,
        "ExchangeTokenResult users_exchange_tokens fallback failed.");

    var link = JsonConvert.DeserializeObject<OvkAboutInstanceLink>("""{"name":"Docs","url":"https://ex/docs"}""");
    Check(link.Name == "Docs" && link.Title == "Docs", "OvkAboutInstanceLink name/title sync failed.");

    var validation = JsonConvert.DeserializeObject<AccountValidationResult>("""
        {"sid":"s1","flow_names":["pass"],"next_step":{"verification_method":"password"},"is_email":true,"login":"alice@example.com"}
        """);
    Check(validation.FlowNames?.Count == 1 && validation.NextStep?.VerificationMethod == "password" && validation.IsEmail == true && validation.Login == "alice@example.com",
        "AccountValidationResult new fields failed.");

    var notif = JsonConvert.DeserializeObject<Notification>("""
        {
          "type": "reply_comment",
          "date": 1700000000,
          "feedback": { "count": 1, "items": [{ "from_id": 3 }], "deactivated": false },
          "parent": { "id": 11, "count": "+5", "post": { "id": 10, "owner_id": 2, "text": "root" } },
          "reply": { "id": 12, "from_id": 2, "text": "my reply" }
        }
        """);
    Check(notif.Feedback?.Items?.Count == 1 && notif.Feedback.Items[0].FromId == 3 && notif.Feedback.Deactivated == null &&
        notif.Parent?.Count == "+5" && notif.Parent?.Post?.Id == 10 && notif.Reply?.Value<int>("id") == 12,
        "Notification feedback/parent/reply polymorphic fields failed.");
});

await Run("Messages and IM models handle v5.80+ important messages, actions, ACLs, 64-bit SortId, server_lp, Go peer errors, and chat previews", async () =>
{
    using var client = new HttpClient(new Handler((request, _) =>
    {
        if (request.RequestUri.AbsolutePath == "/method/messages.getImportantMessages")
            return Task.FromResult(Json("""
                {
                  "response": {
                    "messages": {
                      "count": 1,
                      "items": [
                        {
                          "id": 77,
                          "peer_id": 2000000001,
                          "from_id": 2,
                          "date": 1700000000,
                          "text": "starred",
                          "emoji": 1,
                          "version": 3,
                          "action": { "type": "chat_invite_user", "member_id": 5, "text": "invited" }
                        }
                      ]
                    },
                    "profiles": [{ "id": 2, "first_name": "Alice", "deactivated": false }],
                    "groups": []
                  }
                }
                """));
        throw new Exception("Unexpected path: " + request.RequestUri.AbsolutePath);
    }));

    var api = new OpenVkApi("https://test.invalid", client);
    api.SetAccessToken("fixture");

    var important = await api.Messages.GetImportantMessagesAsync(extended: true);
    Check(important.Count == 1 && important.Items?.Count == 1 && important.Items[0].Id == 77 &&
        important.Items[0].Emoji == true && important.Items[0].Version == 3 &&
        important.Items[0].ActionObject?.Type == "chat_invite_user" && important.Items[0].ActionObject?.MemberId == 5 &&
        important.Profiles?.Count == 1 && important.Profiles[0].Deactivated == null,
        "GetImportantMessagesAsync v5.80+ unwrapping or Message action/emoji fields failed.");

    var conv = JsonConvert.DeserializeObject<Conversation>("""
        {
          "peer": { "id": 2000000001, "type": "chat", "local_id": 1 },
          "sort_id": { "major_id": 5000000000, "minor_id": 6000000000 },
          "can_write": { "allowed": false, "reason": 917 },
          "push_settings": { "sound": 1, "no_sound": false },
          "pinned_message": { "id": 50, "text": "pinned" },
          "chat_settings": {
            "owner_id": 2,
            "admin_ids": [2, 3],
            "title": "Team",
            "acl": { "can_invite": true, "can_change_info": true },
            "permissions": { "invite": "all", "change_info": "owner_and_admins" }
          }
        }
        """);
    Check(conv.SortId?.MajorId64 == 5000000000L && conv.SortId?.MinorId64 == 6000000000L &&
        conv.CanWrite?.Reason == 917 && conv.PushSettings?.Sound == true &&
        conv.PinnedMessage?.Id == 50 && conv.ChatSettings?.OwnerId == 2 &&
        conv.ChatSettings?.Acl?.CanInvite == true && conv.ChatSettings?.Permissions?.Invite == "all",
        "Conversation / SortId64 / ChatSettings ACL+Permissions failed.");

    var lp = JsonConvert.DeserializeObject<LongPollServerInfo>("""{"server_lp":"https://im.invalid/lp","key":"k","ts":1,"lp_server_unavailable":false}""");
    Check(lp.Server == "https://im.invalid/lp" && lp.ServerLp == "https://im.invalid/lp" && lp.LpServerUnavailable == false,
        "LongPollServerInfo server_lp synchronization failed.");

    var peerErr = JsonConvert.DeserializeObject<MessageSendPeerError>("""{"error_code":901,"error_msg":"Blocked","request_params":[{"key":"peer_id","value":"3"}]}""");
    Check(peerErr.Code == 901 && peerErr.Description == "Blocked" && peerErr.RequestParams?.Count == 1,
        "MessageSendPeerError Go IM wire fallback failed.");

    var preview = JsonConvert.DeserializeObject<ChatPreviewDetails>("""
        {"preview":{"local_id":1,"title":"Room","is_member":true,"members":[2,3]},"profiles":[2,3]}
        """);
    Check(preview.Preview?.IsMember == true && preview.Profiles?.Count == 2 && preview.Profiles[0].Id == 2,
        "ChatPreviewDetails integer profiles normalization failed.");
});

static async Task Run(string name, Func<Task> test)
{
    await test();
    Console.WriteLine("PASS " + name);
}

static void Check(bool condition, string message)
{
    if (!condition)
        throw new Exception(message);
}

static HttpResponseMessage Json(string body) =>
    new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

static string QueryValue(Uri uri, string key) => ParseQuery(uri)[key];

static Dictionary<string, string> ParseQuery(Uri uri) => ParseForm(uri.Query.TrimStart('?'));

static Dictionary<string, string> ParseForm(string body)
{
    var dict = new Dictionary<string, string>(StringComparer.Ordinal);
    if (string.IsNullOrEmpty(body))
        return dict;
    foreach (var part in body.Split('&'))
    {
        if (string.IsNullOrEmpty(part))
            continue;
        var kv = part.Split('=', 2);
        var key = WebUtility.UrlDecode(kv[0]);
        var val = kv.Length == 2 ? WebUtility.UrlDecode(kv[1]) : string.Empty;
        dict[key] = val;
    }
    return dict;
}
