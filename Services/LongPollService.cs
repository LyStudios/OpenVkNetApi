using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using System.Threading;
using System.Threading.Tasks;
using OpenVkNetApi.Utils;
using OpenVkNetApi.Events;
using OpenVkNetApi.Models.Messages;

namespace OpenVkNetApi.Services
{
    /// <summary>
    /// Service for managing OpenVK Long Poll connection and dispatching events.
    /// Implements <see cref="IDisposable"/> to ensure proper cleanup of resources.
    /// </summary>
    public sealed class LongPollService : IDisposable
    {
        private readonly OpenVkApi _api;
        private readonly HttpClient _http;
        private readonly bool _ownsHttpClient;
        private readonly object _lifecycleLock = new object();

        private LongPollServerInfo _lp;
        private CancellationTokenSource _internalCts;

        private readonly HashSet<long> _recentIds = new HashSet<long>();
        private readonly Queue<long> _recentIdOrder = new Queue<long>();
        private const int MaxRecentIds = 1000;

        private bool _disposed;

        private int _wait = 25;
        private int _mode = 234;
        private readonly int _version = 3;

        /// <summary>
        /// Gets or sets the bitmask mode for Long Poll requests (default: 234 = attachments + extended + pts + extra platform + random_id).
        /// </summary>
        public int Mode
        {
            get => _mode;
            set => _mode = value;
        }

        /// <summary>
        /// Occurs when a new message is received via Long Poll.
        /// </summary>
        public event EventHandler<NewMessageEventArgs> OnMessageNew;

        /// <summary>
        /// Occurs when an existing message is edited.
        /// </summary>
        public event EventHandler<MessageEditEventArgs> OnMessageEdit;

        /// <summary>
        /// Occurs when messages in a conversation are marked as read.
        /// </summary>
        public event EventHandler<MessagesReadEventArgs> OnMessagesRead;

        /// <summary>
        /// Occurs when a friend/user comes online.
        /// </summary>
        public event EventHandler<UserOnlineEventArgs> OnUserOnline;

        /// <summary>
        /// Occurs when a friend/user goes offline.
        /// </summary>
        public event EventHandler<UserOfflineEventArgs> OnUserOffline;

        /// <summary>
        /// Occurs when chat information or settings change.
        /// </summary>
        public event EventHandler<ChatChangeEventArgs> OnChatChanged;

        /// <summary>
        /// Occurs when the total unread messages counter is updated.
        /// </summary>
        public event EventHandler<UnreadCountEventArgs> OnUnreadCountChanged;

        /// <summary>
        /// Occurs when a user starts typing a message or recording an audio message in a conversation.
        /// </summary>
        public event EventHandler<UserTypingEventArgs> OnUserTyping;

        /// <summary>
        /// Occurs when an error is encountered during the Long Poll process.
        /// </summary>
        public event EventHandler<LongPollErrorEventArgs> OnError;

        /// <summary>
        /// Initializes a new instance of the <see cref="LongPollService"/> class.
        /// </summary>
        /// <param name="api">The OpenVkApi instance to use for API calls.</param>
        /// <param name="client">An optional custom <see cref="HttpClient"/> instance to use. If null, a new one is created.</param>
        public LongPollService(OpenVkApi api, HttpClient client = null)
        {
            _api = api ?? throw new ArgumentNullException(nameof(api));
            _ownsHttpClient = client == null;
            _http = client ?? new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(70) // > wait
            };

        }

        /// <summary>
        /// Starts listening for Long Poll events asynchronously.
        /// Can be called safely multiple times; subsequent calls while running will be ignored.
        /// </summary>
        /// <param name="externalCt">An optional external <see cref="CancellationToken"/> to cancel the listening process.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="Exception">Thrown if initial Long Poll server information cannot be obtained.</exception>
        public async Task StartAsync(CancellationToken externalCt = default)
        {
            CancellationTokenSource source;
            lock (_lifecycleLock)
            {
                if (_disposed)
                    throw new ObjectDisposedException(nameof(LongPollService));
                if (_internalCts != null)
                    return;

                source = CancellationTokenSource.CreateLinkedTokenSource(externalCt);
                _internalCts = source;
                _recentIds.Clear();
                _recentIdOrder.Clear();
            }

            try
            {
                if (!await RefreshServerAsync(source.Token))
                    throw new InvalidOperationException("Failed to get LongPoll server.");

                await PollLoopAsync(source.Token);
            }
            catch (OperationCanceledException) when (source.IsCancellationRequested)
            {
            }
            finally
            {
                lock (_lifecycleLock)
                {
                    _internalCts = null;
                    source.Dispose();
                }
            }
        }

        /// <summary>
        /// Stops the Long Poll listening process.
        /// </summary>
        public void Stop()
        {
            lock (_lifecycleLock)
                _internalCts?.Cancel();
        }

        /// <summary>
        /// The main asynchronous loop for polling the Long Poll server.
        /// </summary>
        /// <param name="ct">The cancellation token to observe.</param>
        private async Task PollLoopAsync(CancellationToken ct)
        {
            int retryDelay = 1000;

            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (_lp == null)
                    {
                        bool ok = await RefreshServerAsync(ct);
                        if (!ok)
                        {
                            await Task.Delay(retryDelay, ct);
                            retryDelay = Math.Min(retryDelay + 1000, 10000);
                            continue;
                        }
                    }

                    string server = SanitizeServerUrl(_lp.Server);
                    string sep = server.Contains("?") ? "&" : "?";
                    string url =
                        server +
                        sep + "act=a_check" +
                        "&key=" + Uri.EscapeDataString(_lp.Key ?? string.Empty) +
                        "&ts=" + _lp.Ts.ToString(CultureInfo.InvariantCulture) +
                        "&wait=" + _wait.ToString(CultureInfo.InvariantCulture) +
                        "&mode=" + _mode.ToString(CultureInfo.InvariantCulture) +
                        "&version=" + _version.ToString(CultureInfo.InvariantCulture);

                    string json;
                    using (var request = OpenVkApi.CreateRequest(HttpMethod.Get, url, _http))
                    using (var resp = await _http.SendAsync(request, ct))
                    {
                        if (resp.StatusCode == HttpStatusCode.Unauthorized || resp.StatusCode == HttpStatusCode.Forbidden)
                            _lp = null;
                        resp.EnsureSuccessStatusCode();
                        json = resp.Content == null ? null : await resp.Content.ReadAsStringAsync();
                    }

                    ct.ThrowIfCancellationRequested();
                    if (string.IsNullOrWhiteSpace(json))
                        throw new OvkApiException(-1, "The Long Poll server returned an empty response.");

                    await HandleResponseAsync(json.TrimStart(), ct);

                    retryDelay = 1000;
                }
                catch (Exception) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Raise(OnError, new LongPollErrorEventArgs("LongPoll request error", ex));

                    await Task.Delay(retryDelay, ct);
                    retryDelay = Math.Min(retryDelay + 1000, 10000);
                }
            }
        }

        /// <summary>
        /// Handles the JSON response received from the Long Poll server.
        /// </summary>
        /// <param name="json">The raw JSON string from the server.</param>
        /// <param name="ct">The cancellation token to observe.</param>
        private async Task HandleResponseAsync(string json, CancellationToken ct)
        {
            if (json[0] == '{')
            {
                var lp = ResponseJson.Deserialize<RawLongPollResponse>(json);
                if (lp.Failed != null)
                {
                    await HandleFailedAsync(lp.Failed.Value, lp.Ts, ct);
                    return;
                }

                if (!lp.Ts.HasValue || lp.Ts.Value < 0 || lp.Updates == null)
                    throw new OvkApiException(-1, "The Long Poll response is missing a cursor or updates.");

                ProcessUpdates(lp.Updates);
                _lp.Ts = lp.Ts.Value;
            }
            else if (json[0] == '[')
            {
                var updates = ResponseJson.Deserialize<List<List<object>>>(json);
                if (updates != null)
                    ProcessUpdates(updates);

                await RefreshServerAsync(ct);
            }
            else
            {
                throw new OvkApiException(-1, "The Long Poll server returned an invalid response.");
            }
        }

        /// <summary>
        /// Handles specific 'failed' error codes returned by the Long Poll server.
        /// </summary>
        /// <param name="code">The error code (e.g., 1, 2, 3).</param>
        /// <param name="newTs">The new 'ts' value provided by the server, if any.</param>
        /// <param name="ct">The cancellation token to observe.</param>
        private async Task HandleFailedAsync(int code, long? newTs, CancellationToken ct)
        {
            switch (code)
            {
                case 1:
                    if (!newTs.HasValue || newTs.Value < 0)
                        throw new OvkApiException(-1, "The Long Poll response is missing a replacement cursor.");
                    _lp.Ts = newTs.Value;
                    break;

                case 2:
                case 3:
                    await RefreshServerAsync(ct);
                    break;

                default:
                    Raise(OnError, new LongPollErrorEventArgs("Unknown failed code", null, code));
                    await RefreshServerAsync(ct);
                    break;
            }
        }

        private void Raise<T>(EventHandler<T> handlers, T args) where T : EventArgs
        {
            if (handlers == null)
                return;

            foreach (EventHandler<T> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, args);
                }
                catch (Exception ex)
                {
                    if (!(args is LongPollErrorEventArgs))
                        Raise(OnError, new LongPollErrorEventArgs("LongPoll event handler failed", ex));
                }
            }
        }

        /// <summary>
        /// Processes a list of raw Long Poll updates.
        /// </summary>
        /// <param name="updates">The list of raw updates (e.g., `[[4, ...], [4, ...]]`).</param>
        private void ProcessUpdates(List<List<object>> updates)
        {
            foreach (var u in updates)
            {
                if (u == null || u.Count == 0) continue;

                if (!int.TryParse(u[0]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int type))
                    continue;

                switch (type)
                {
                    case 4:
                        ProcessNewMessage(u);
                        break;

                    case 5:
                        ProcessMessageEdit(u);
                        break;

                    case 6:
                        ProcessMessagesRead(u, isOutgoing: false);
                        break;

                    case 7:
                        ProcessMessagesRead(u, isOutgoing: true);
                        break;

                    case 8:
                        ProcessUserOnline(u);
                        break;

                    case 9:
                        ProcessUserOffline(u);
                        break;

                    case 51:
                        ProcessChatChangedUnknown(u);
                        break;

                    case 52:
                        ProcessChatChangedTyped(u);
                        break;

                    case 61:
                        ProcessUserTypingDm(u);
                        break;

                    case 62:
                        ProcessUserTypingChat(u);
                        break;

                    case 63:
                        ProcessUserActivityV3(u, isAudio: false);
                        break;

                    case 64:
                        ProcessUserActivityV3(u, isAudio: true);
                        break;

                    case 80:
                        ProcessUnreadCount(u);
                        break;
                }
            }
        }

        private void ProcessNewMessage(List<object> u)
        {
            long msgId = SafeLong(u, 1);
            if (msgId == 0) return;

            if (!_recentIds.Add(msgId))
                return;

            _recentIdOrder.Enqueue(msgId);
            if (_recentIdOrder.Count > MaxRecentIds)
                _recentIds.Remove(_recentIdOrder.Dequeue());

            int flags = SafeInt(u, 2);
            long peerId = SafeLong(u, 3);
            long date = SafeLong(u, 4);

            bool hasSubject = u.Count > 6 && u[6] is string;
            int textIndex = hasSubject ? 6 : 5;
            string text = u.Count > textIndex ? u[textIndex] as string : null;

            long fromId = peerId;
            long cmid = hasSubject ? 0 : SafeLong(u, 9);
            long? randomId = null;
            for (int i = textIndex + 1; i < u.Count; i++)
            {
                if (u[i] is JObject metadata)
                {
                    if (long.TryParse((metadata["minor_id"] ?? metadata["conversation_message_id"] ??
                        metadata["cmid"])?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var localId) && localId > 0)
                        cmid = localId;

                    if (peerId > 2000000000L && long.TryParse(metadata["from"]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var sender) && sender != 0)
                        fromId = sender;
                }
                else if ((hasSubject || i == 8) && !randomId.HasValue && long.TryParse(u[i]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
                {
                    randomId = value;
                }
            }

            var msg = new Message
            {
                Id = msgId,
                PeerId = peerId,
                FromId = fromId,
                Date = date,
                Text = text,
                RandomId = randomId,
                ConversationMessageId = cmid > 0 ? cmid : (long?)null,
                Out = (flags & 2) != 0 ? 1 : 0,
                ReadState = (flags & 1) == 0 ? 1 : 0
            };

            Raise(OnMessageNew, new NewMessageEventArgs(msg));
        }

        private void ProcessMessageEdit(List<object> u)
        {
            long msgId = SafeLong(u, 1);
            int flags = SafeInt(u, 2);
            long peerId = SafeLong(u, 3);
            long date = SafeLong(u, 4);
            string text = u.Count > 5 ? u[5]?.ToString() : "";

            Raise(OnMessageEdit, new MessageEditEventArgs(msgId, peerId, text, date, flags));
        }

        private void ProcessMessagesRead(List<object> u, bool isOutgoing)
        {
            long peerId = SafeLong(u, 1);
            long localId = SafeLong(u, 2);

            Raise(OnMessagesRead, new MessagesReadEventArgs(peerId, localId, isOutgoing));
        }

        private void ProcessUserOnline(List<object> u)
        {
            long signedUserId = SafeLong(u, 1);
            if (signedUserId == long.MinValue) return;
            long userId = Math.Abs(signedUserId);
            int extra = SafeInt(u, 2);
            int platformId = extra & 0xFF;
            long timestamp = SafeLong(u, 3);

            Raise(OnUserOnline, new UserOnlineEventArgs(userId, platformId, timestamp));
        }

        private void ProcessUserOffline(List<object> u)
        {
            long signedUserId = SafeLong(u, 1);
            if (signedUserId == long.MinValue) return;
            long userId = Math.Abs(signedUserId);
            int flags = SafeInt(u, 2);
            long timestamp = SafeLong(u, 3);

            Raise(OnUserOffline, new UserOfflineEventArgs(userId, flags, timestamp));
        }

        private void ProcessChatChangedUnknown(List<object> u)
        {
            long rawId = SafeLong(u, 1);
            long peerId = rawId > 2000000000L ? rawId : 2000000000L + rawId;
            long chatId = rawId > 2000000000L ? rawId - 2000000000L : rawId;
            bool self = SafeInt(u, 2) == 1;

            Raise(OnChatChanged, new ChatChangeEventArgs(chatId, peerId, 0, self));
        }

        private void ProcessChatChangedTyped(List<object> u)
        {
            int typeId = SafeInt(u, 1);
            long peerId = SafeLong(u, 2);
            long chatId = peerId > 2000000000L ? peerId - 2000000000L : peerId;

            Raise(OnChatChanged, new ChatChangeEventArgs(chatId, peerId, typeId, false));
        }

        private void ProcessUserTypingDm(List<object> u)
        {
            long userId = SafeLong(u, 1);
            if (userId > 0)
            {
                Raise(OnUserTyping, new UserTypingEventArgs(userId, userId, null, false));
            }
        }

        private void ProcessUserTypingChat(List<object> u)
        {
            long userId = SafeLong(u, 1);
            long chatId = SafeLong(u, 2);
            if (userId > 0 && chatId > 0)
            {
                long peerId = 2000000000L + chatId;
                Raise(OnUserTyping, new UserTypingEventArgs(userId, peerId, chatId, false));
            }
        }

        private void ProcessUserActivityV3(List<object> u, bool isAudio)
        {
            if (u.Count < 3) return;

            long peerId;
            var userIds = new List<long>();
            ExtractUsersAndPeer(u, out peerId, userIds);

            long? chatId = peerId > 2000000000L ? peerId - 2000000000L : (long?)null;
            foreach (var uid in userIds)
            {
                if (uid > 0)
                {
                    Raise(OnUserTyping, new UserTypingEventArgs(uid, peerId, chatId, isAudio));
                }
            }
        }

        private static void ExtractUsersAndPeer(List<object> u, out long peerId, List<long> userIds)
        {
            peerId = 0;
            if (u[1] is Newtonsoft.Json.Linq.JArray jArr1)
            {
                foreach (var item in jArr1)
                {
                    if (long.TryParse(item?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
                        userIds.Add(id);
                }
                peerId = SafeLong(u, 2);
            }
            else if (u[2] is Newtonsoft.Json.Linq.JArray jArr2)
            {
                peerId = SafeLong(u, 1);
                foreach (var item in jArr2)
                {
                    if (long.TryParse(item?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out long id))
                        userIds.Add(id);
                }
            }
            else
            {
                long id1 = SafeLong(u, 1);
                long id2 = SafeLong(u, 2);
                if (id2 > 2000000000L || id2 < 0)
                {
                    peerId = id2;
                    if (id1 > 0) userIds.Add(id1);
                }
                else
                {
                    peerId = id1;
                    if (id2 > 0) userIds.Add(id2);
                    else if (id1 > 0) userIds.Add(id1);
                }
            }
        }

        private void ProcessUnreadCount(List<object> u)
        {
            int count = SafeInt(u, 1);
            Raise(OnUnreadCountChanged, new UnreadCountEventArgs(count));
        }

        /// <summary>
        /// Safely attempts to convert an element from the update list to an integer.
        /// </summary>
        /// <param name="a">The list of update elements.</param>
        /// <param name="i">The index of the element to convert.</param>
        /// <returns>The integer value if successful, otherwise 0.</returns>
        private static int SafeInt(List<object> a, int i)
            => a.Count > i && int.TryParse(a[i]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : 0;

        /// <summary>
        /// Safely attempts to convert an element from the update list to a long integer.
        /// </summary>
        /// <param name="a">The list of update elements.</param>
        /// <param name="i">The index of the element to convert.</param>
        /// <returns>The long integer value if successful, otherwise 0.</returns>
        private static long SafeLong(List<object> a, int i)
            => a.Count > i && long.TryParse(a[i]?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : 0;

        /// <summary>
        /// Asynchronously obtains or refreshes the Long Poll server connection information.
        /// </summary>
        /// <param name="ct">The cancellation token to observe.</param>
        /// <returns><see langword="true"/> if server info was successfully obtained; otherwise, <see langword="false"/>.</returns>
        private async Task<bool> RefreshServerAsync(CancellationToken ct)
        {
            _lp = null;
            try
            {
                _lp = await _api.Messages
                    .GetLongPollServerAsync(1, _version, null, ct);

                if (_lp != null && !string.IsNullOrEmpty(_lp.Server))
                {
                    _lp.Server = SanitizeServerUrl(_lp.Server);
                }

                if (_lp != null && !string.IsNullOrWhiteSpace(_lp.Server) && !string.IsNullOrWhiteSpace(_lp.Key))
                    return true;

                _lp = null;
                return false;
            }
            catch (Exception) when (ct.IsCancellationRequested)
            {
                throw new OperationCanceledException(ct);
            }
            catch (Exception ex)
            {
                Raise(OnError, new LongPollErrorEventArgs("GetLongPollServer failed", ex));

                await Task.Delay(1500, ct);
                return false;
            }
        }

        /// <summary>
        /// Ensures that the Long Poll server URL has an absolute HTTP or HTTPS scheme.
        /// </summary>
        /// <param name="server">The raw server URL returned by the API.</param>
        /// <returns>A well-formed absolute URL string.</returns>
        private string SanitizeServerUrl(string server)
        {
            if (string.IsNullOrEmpty(server))
                return server;

            server = server.Trim();
            string defaultScheme = (!string.IsNullOrEmpty(_api.BaseUrl) && _api.BaseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                ? "http:"
                : "https:";

            if (server.StartsWith("//"))
            {
                return defaultScheme + server;
            }

            if (!server.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !server.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return defaultScheme + "//" + server;
            }

            return server;
        }

        /// <summary>
        /// Sets the Long Poll wait time for server responses.
        /// </summary>
        /// <param name="seconds">The number of seconds to wait. Clamped between 0 and 60 seconds.</param>
        public void SetWait(int seconds)
            => _wait = Math.Max(0, Math.Min(60, seconds));

        /// <summary>
        /// Sets the Long Poll bitmask mode for additional event fields.
        /// </summary>
        /// <param name="mode">The bitmask mode.</param>
        public void SetMode(int mode)
            => _mode = mode;

        /// <summary>
        /// Disposes of managed and unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            lock (_lifecycleLock)
            {
                if (_disposed)
                    return;

                _disposed = true;
                _internalCts?.Cancel();
            }

            if (_ownsHttpClient)
                _http.Dispose();
        }
    }
}
