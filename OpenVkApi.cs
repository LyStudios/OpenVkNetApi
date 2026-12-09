using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Methods;
using OpenVkNetApi.Models;
using OpenVkNetApi.Services;
using OpenVkNetApi.Utils;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace OpenVkNetApi
{
    /// <summary>
    /// The main class for interacting with the OpenVK API.
    /// Encapsulates authentication and HTTP requests to API methods.
    /// </summary>
    public class OpenVkApi
    {
        /// <summary>
        /// The HTTP client for making requests.
        /// </summary>
        internal readonly HttpClient HttpClient;

        /// <summary>
        /// The base URL of the API (e.g., https://ovk.to).
        /// </summary>
        private string _baseUrl;
        private readonly object _credentialsLock = new object();
        private long _credentialsRevision;

        /// <summary>
        /// Gets the base URL of the API.
        /// </summary>
        public string BaseUrl => _baseUrl;

        /// <summary>
        /// The authorization token used for API requests.
        /// </summary>
        public string AccessToken { get; private set; }

        /// <summary>
        /// Sends the token in an Authorization header. Enable this for instances that support Bearer authentication.
        /// </summary>
        public bool UseBearerAuthentication { get; set; }


        /// <summary>
        /// The native OpenVK API version ("5.9999").
        /// </summary>
        public const string ApiVersion = "5.9999";

        /// <summary>
        /// Provides methods for working with audio.
        /// </summary>
        public Audio Audio { get; }

        /// <summary>
        /// Provides methods for working with authentication.
        /// </summary>
        public Methods.Auth Auth { get; }

        /// <summary>
        /// Provides methods for working with accounts.
        /// </summary>
        public Account Account { get; }

        /// <summary>
        /// Provides methods for managing user activity status.
        /// </summary>
        public Activity Activity { get; }

        /// <summary>
        /// Provides methods for working with board topics.
        /// </summary>
        public Board Board { get; }

        /// <summary>
        /// Provides methods for interacting with captcha.
        /// </summary>
        public Captcha Captcha { get; }

        /// <summary>
        /// Provides methods for working with documents.
        /// </summary>
        public Docs Docs { get; }

        /// <summary>
        /// Provides methods for executing custom scripts and procedures.
        /// </summary>
        public Execute Execute { get; }

        /// <summary>Executes multiple OpenVK calls in one request.</summary>
        public Batch Batch { get; }

        /// <summary>
        /// Provides methods for working with friends.
        /// </summary>
        public Friends Friends { get; }

        /// <summary>
        /// Provides methods for working with gifts.
        /// </summary>
        public Gifts Gifts { get; }

        /// <summary>
        /// Provides methods for working with groups.
        /// </summary>
        public Groups Groups { get; }

        /// <summary>
        /// Provides methods for working with likes.
        /// </summary>
        public Likes Likes { get; }

        /// <summary>Provides the OpenVK internal notification route.</summary>
        public Internal Internal { get; }


        /// <summary>
        /// Provides methods for working with messages.
        /// </summary>
        public Messages Messages { get; }

        /// <summary>
        /// Provides methods for working with Long Poll events.
        /// </summary>
        public LongPollService LongPoll { get; }

        /// <summary>
        /// Provides methods for working with the newsfeed.
        /// </summary>
        public Newsfeed Newsfeed { get; }

        /// <summary>
        /// Provides methods for working with notes.
        /// </summary>
        public Notes Notes { get; }

        /// <summary>
        /// Provides methods for working with notifications.
        /// </summary>
        public Notifications Notifications { get; }

        /// <summary>
        /// Provides methods for working with Ovk-specific features.
        /// </summary>
        public Ovk Ovk { get; }

        /// <summary>
        /// Provides methods for working with payments.
        /// </summary>
        public Pay Pay { get; }

        /// <summary>
        /// Provides methods for working with photos.
        /// </summary>
        public Photos Photos { get; }

        /// <summary>
        /// Provides methods for working with places and geographic data.
        /// </summary>
        public Places Places { get; }

        /// <summary>
        /// Provides methods for working with polls.
        /// </summary>
        public Polls Polls { get; }

        /// <summary>
        /// Provides methods for working with reports.
        /// </summary>
        public Reports Reports { get; }

        /// <summary>
        /// Provides methods for working with user statuses.
        /// </summary>
        public Status Status { get; }

        /// <summary>
        /// Provides methods for working with stickers and sticker packs.
        /// </summary>
        public Stickers Stickers { get; }

        /// <summary>
        /// Provides methods for working with the store catalog, products, and stickers keywords.
        /// </summary>
        public Methods.Store Store { get; }

        /// <summary>
        /// Provides methods for working with users.
        /// </summary>
        public Users Users { get; }

        /// <summary>
        /// Provides utility methods.
        /// </summary>
        public Methods.Utils Utils { get; }

        /// <summary>
        /// Provides methods for working with videos.
        /// </summary>
        public Video Video { get; }

        /// <summary>
        /// Provides methods for working with wall posts.
        /// </summary>
        public Wall Wall { get; }

        /// <summary>
        /// Provides methods for working with mini apps.
        /// </summary>
        public Apps Apps { get; }

        /// <summary>
        /// Provides methods for working with calls.
        /// </summary>
        public Calls Calls { get; }

        /// <summary>
        /// Provides methods for working with channels.
        /// </summary>
        public Channels Channels { get; }

        /// <summary>
        /// Provides methods for managing real-time queue notifications.
        /// </summary>
        public Queue Queue { get; }

        /// <summary>
        /// Provides search helper methods.
        /// </summary>
        public Search Search { get; }

        /// <summary>
        /// Provides methods for tracking stats and metrics.
        /// </summary>
        public Stats Stats { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenVkApi"/> class.
        /// </summary>
        /// <param name="baseUrl">The base URL of the API.</param>
        /// <param name="httpClient">An optional custom <see cref="HttpClient"/> instance.</param>
        public OpenVkApi(string baseUrl, HttpClient httpClient = null)
        {
            _baseUrl = (baseUrl ?? string.Empty).Trim().TrimEnd('/');
            HttpClient = httpClient ?? new HttpClient();

            Account = new Account(this);
            Activity = new Activity(this);
            Apps = new Apps(this);
            Audio = new Audio(this);
            Auth = new Methods.Auth(this);
            Board = new Board(this);
            Calls = new Calls(this);
            Captcha = new Captcha(this);
            Channels = new Channels(this);
            Docs = new Docs(this);
            Execute = new Execute(this);
            Batch = new Batch(this);
            Friends = new Friends(this);
            Gifts = new Gifts(this);
            Groups = new Groups(this);
            Internal = new Internal(this);
            Likes = new Likes(this);
            Photos = new Photos(this);
            Places = new Places(this);
            Messages = new Messages(this);
            LongPoll = new LongPollService(this);
            Newsfeed = new Newsfeed(this);
            Notes = new Notes(this);
            Notifications = new Notifications(this);
            Ovk = new Ovk(this);
            Pay = new Pay(this);
            Polls = new Polls(this);
            Queue = new Queue(this);
            Reports = new Reports(this);
            Search = new Search(this);
            Stats = new Stats(this);
            Status = new Status(this);
            Stickers = new Stickers(this);
            Store = new Methods.Store(this);
            Users = new Users(this);
            Utils = new Methods.Utils(this);
            Video = new Video(this);
            Wall = new Wall(this);
        }

        /// <summary>
        /// Sets the access token for subsequent API calls.
        /// </summary>
        /// <param name="token">The access token string.</param>
        public void SetAccessToken(string token)
        {
            lock (_credentialsLock)
            {
                AccessToken = token;
                _credentialsRevision++;
            }
        }

        /// <summary>Changes the instance address, clears credentials and stops Long Poll when the address changes.</summary>
        public void SetBaseUrl(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                return;

            var normalized = baseUrl.Trim().TrimEnd('/');
            lock (_credentialsLock)
            {
                if (string.Equals(_baseUrl, normalized, StringComparison.Ordinal))
                    return;

                _baseUrl = normalized;
                AccessToken = null;
                _credentialsRevision++;
            }

            LongPoll.Stop();
        }

        /// <summary>
        /// Resolves a relative or protocol-relative URL to an absolute URL using the current instance's BaseUrl.
        /// If the URL is already absolute or base URL is not configured, it returns the URL unchanged.
        /// </summary>
        /// <param name="url">The relative or absolute URL to resolve.</param>
        /// <returns>An absolute URL string, or the input string if base URL is unknown or input is empty.</returns>
        public string ResolveAbsoluteUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return url;

            url = url.Trim();

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            if (url.StartsWith("//"))
            {
                string scheme = !string.IsNullOrEmpty(_baseUrl) &&
                    _baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                    ? "http:"
                    : "https:";
                return scheme + url;
            }

            if (string.IsNullOrEmpty(_baseUrl))
                return url;

            var baseUri = _baseUrl.TrimEnd('/');
            if (!url.StartsWith("/"))
                url = "/" + url;

            return baseUri + url;
        }

        /// <summary>
        /// Authenticates using a username and password to obtain an <see cref="Auth"/> object.
        /// </summary>
        /// <param name="username">The user's login name.</param>
        /// <param name="password">The user's password.</param>
        /// <param name="clientName">The name of the client application (defaults to "OpenVkNetApi").</param>
        /// <param name="twoFactorCode">The two-factor authentication code, if required.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>An object containing authentication data.</returns>
        /// <exception cref="HttpRequestException">Thrown on request failure.</exception>
        /// <exception cref="OvkApiException">Thrown on API errors or response parsing failures.</exception>
        public Task<Models.Auth.Auth> AuthorizeAsync(
            string username,
            string password,
            string clientName = "OpenVkNetApi",
            string twoFactorCode = null,
            CancellationToken ct = default)
        {
            return AuthorizeWithOptionsAsync(username, password, new Models.Auth.TokenLoginOptions
            {
                ClientName = clientName,
                TwoFactorCode = twoFactorCode
            }, ct);
        }

        /// <summary>
        /// Authenticates via /token with explicit client registration and token reuse options.
        /// </summary>
        public async Task<Models.Auth.Auth> AuthorizeWithOptionsAsync(
            string username, string password, Models.Auth.TokenLoginOptions options, CancellationToken ct = default)
        {
            options = options ?? new Models.Auth.TokenLoginOptions();
            string baseUrl;
            long revision;
            lock (_credentialsLock)
            {
                baseUrl = _baseUrl;
                revision = ++_credentialsRevision;
            }

            var values = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", password),
                new KeyValuePair<string, string>("grant_type", options.GrantType ?? "password")
            };
            if (options.ClientName != null)
                values.Add(new KeyValuePair<string, string>("client_name", options.ClientName));
            else if (!options.ClientId.HasValue)
                values.Add(new KeyValuePair<string, string>("client_name", "OpenVkNetApi"));
            if (options.ClientId.HasValue)
                values.Add(new KeyValuePair<string, string>("client_id",
                    options.ClientId.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)));
            if (!string.IsNullOrEmpty(options.TwoFactorCode))
                values.Add(new KeyValuePair<string, string>("code", options.TwoFactorCode));
            if (options.AcceptsStale)
                values.Add(new KeyValuePair<string, string>("accepts_stale", "1"));

            var server = GetServerUri(baseUrl);
            string root = server.AbsoluteUri.TrimEnd('/');
            if (server.AbsolutePath.TrimEnd('/').EndsWith("/method", StringComparison.OrdinalIgnoreCase))
                root = root.Substring(0, root.Length - "/method".Length);

            using (var request = CreateRequest(HttpMethod.Post, root + "/token", HttpClient))
            {
                request.Content = CreateFormContent(values);
                var envelope = await SendAsync(request, ct).ConfigureAwait(false);
                var data = ResponseJson.Convert<Models.Auth.Auth>(envelope);
                if (data == null || string.IsNullOrEmpty(data.AccessToken))
                    throw new OvkApiException(-1, "Server returned empty authorization response");

                lock (_credentialsLock)
                {
                    if (_credentialsRevision == revision)
                        AccessToken = data.AccessToken;
                }

                return data;
            }
        }

        /// <summary>
        /// Executes a GET API call.
        /// </summary>
        /// <typeparam name="T">The type of the expected result.</typeparam>
        /// <param name="method">The API method name.</param>
        /// <param name="parameters">Request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A result of type <typeparamref name="T"/>.</returns>
        internal Task<T> CallApiAsync<T>(string method, Dictionary<string, string> parameters = null, CancellationToken ct = default)
            => CallApiInternalAsync<T>(HttpMethod.Get, method, parameters, ct);

        /// <summary>
        /// Executes a POST API call.
        /// </summary>
        /// <typeparam name="T">The type of the expected result.</typeparam>
        /// <param name="method">The API method name.</param>
        /// <param name="parameters">Request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>A result of type <typeparamref name="T"/>.</returns>
        internal Task<T> CallApiPostAsync<T>(string method, Dictionary<string, string> parameters = null, CancellationToken ct = default)
            => CallApiInternalAsync<T>(HttpMethod.Post, method, parameters, ct);

        /// <summary>
        /// Internal mechanism for all API calls.
        /// </summary>
        /// <typeparam name="T">The expected response type.</typeparam>
        /// <param name="httpMethod">The HTTP method (GET or POST).</param>
        /// <param name="method">The API method name.</param>
        /// <param name="parameters">Request parameters.</param>
        /// <param name="ct">A cancellation token for the operation.</param>
        /// <returns>The API response, deserialized to the specified type.</returns>
        /// <exception cref="InvalidOperationException">Thrown if the API is not authorized.</exception>
        /// <exception cref="HttpRequestException">Thrown if the request fails to send.</exception>
        /// <exception cref="OvkApiException">Thrown if the server returns an API error or an invalid response.</exception>
        private async Task<T> CallApiInternalAsync<T>(
            HttpMethod httpMethod, string method, Dictionary<string, string> parameters, CancellationToken ct)
        {
            var envelope = await CallEnvelopeAsync(httpMethod, method, parameters, ct).ConfigureAwait(false);
            return ResponseJson.Convert<T>(GetResponse(envelope));
        }

        /// <summary>
        /// Calls an OpenVK method with wire parameter names and returns its full JSON envelope.
        /// </summary>
        /// <param name="method">An OpenVK route such as <c>messages.getUnreadConversations</c>.</param>
        /// <param name="parameters">Values to send using the server's parameter names.</param>
        /// <param name="useGet">Uses the query string instead of a form body. Defaults to POST.</param>
        /// <param name="ct">A cancellation token for the request.</param>
        /// <returns>The full JSON envelope, including any method-specific metadata.</returns>
        public Task<JObject> CallRawAsync(string method, IReadOnlyDictionary<string, string> parameters = null,
            bool useGet = false, CancellationToken ct = default)
        {
            return CallRawVersionAsync(method, ApiVersion, parameters, useGet, ct);
        }

        /// <summary>Calls a route with an explicit OpenVK API version and returns its JSON envelope.</summary>
        /// <param name="method">An OpenVK route such as <c>users.get</c>.</param>
        /// <param name="apiVersion">A numeric major and minor version such as <c>5.80</c>.</param>
        /// <param name="parameters">Values indexed by OpenVK wire parameter names.</param>
        /// <param name="useGet">Sends the parameters in the query string instead of the form body.</param>
        /// <param name="ct">A cancellation token for the request.</param>
        public Task<JObject> CallRawVersionAsync(string method, string apiVersion,
            IReadOnlyDictionary<string, string> parameters = null, bool useGet = false, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(method))
                throw new ArgumentException("Expected an OpenVK method name.", nameof(method));
            if (apiVersion == null || !System.Text.RegularExpressions.Regex.IsMatch(apiVersion, @"\A[0-9]+\.[0-9]+\z"))
                throw new ArgumentException("Expected an API version in major.minor form.", nameof(apiVersion));

            var requestParameters = parameters?.ToDictionary(pair => pair.Key, pair => pair.Value);
            return CallEnvelopeAsync(useGet ? HttpMethod.Get : HttpMethod.Post, method, requestParameters, ct, apiVersion);
        }

        internal static JToken GetResponse(JObject envelope, bool allowNull = false)
        {
            var response = envelope["response"];
            if (response == null || (!allowNull && response.Type == JTokenType.Null))
                throw new OvkApiException(-1, "Server returned empty response");

            return response;
        }

        internal async Task<JObject> CallEnvelopeAsync(
            HttpMethod httpMethod, string method, Dictionary<string, string> parameters, CancellationToken ct,
            string apiVersion = ApiVersion)
        {
            using (var request = CreateApiRequest(httpMethod, method, parameters, apiVersion))
                return await SendAsync(request, ct).ConfigureAwait(false);
        }

        internal async Task<string> CallRssAsync(string method, Dictionary<string, string> parameters, CancellationToken ct)
        {
            using (var request = CreateApiRequest(HttpMethod.Get, method, parameters))
            using (var response = await HttpClient.SendAsync(request, ct).ConfigureAwait(false))
            {
                var body = response.Content == null ? null : await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var mediaType = response.Content?.Headers.ContentType?.MediaType;
                if (response.IsSuccessStatusCode &&
                    string.Equals(mediaType, "application/rss+xml", StringComparison.OrdinalIgnoreCase))
                    return body;

                ParseEnvelope(response, body);
                throw new OvkApiException(-1, "The server did not return an RSS feed.");
            }
        }

        private HttpRequestMessage CreateApiRequest(HttpMethod httpMethod, string method, Dictionary<string, string> parameters,
            string apiVersion = ApiVersion)
        {
            string baseUrl;
            string token;
            lock (_credentialsLock)
            {
                baseUrl = _baseUrl;
                token = AccessToken?.Trim();
            }

            string cleanMethod = method.Trim();
            if (cleanMethod.StartsWith("method/", StringComparison.OrdinalIgnoreCase))
                cleanMethod = cleanMethod.Substring("method/".Length);

            if (!System.Text.RegularExpressions.Regex.IsMatch(cleanMethod, @"\A[A-Za-z0-9_]+(?:\.[A-Za-z0-9_]+)?\z"))
                throw new ArgumentException("Expected an OpenVK method or procedure name.", nameof(method));

            if (string.IsNullOrEmpty(token) && !AllowAnonymousAttribute.IsAnonymous(cleanMethod))
                throw new InvalidOperationException($"API is not authorized. Method '{cleanMethod}' requires authorization. Call AuthorizeAsync() first.");

            var server = GetServerUri(baseUrl);
            string root = server.AbsoluteUri.TrimEnd('/');
            string prefix = server.AbsolutePath.TrimEnd('/').EndsWith("/method", StringComparison.OrdinalIgnoreCase)
                ? "/" : "/method/";
            var url = new System.Text.StringBuilder(root + prefix + cleanMethod + "?v=" + apiVersion);
            bool useBearer = UseBearerAuthentication;
            if (!useBearer && !string.IsNullOrEmpty(token))
                url.Append("&access_token=").Append(Uri.EscapeDataString(token));

            var body = new List<KeyValuePair<string, string>>();
            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    if (string.IsNullOrWhiteSpace(parameter.Key))
                        continue;

                    string key = parameter.Key.Trim();
                    if (string.Equals(key, "v", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(key, "access_token", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string value = parameter.Value ?? string.Empty;
                    if (httpMethod == HttpMethod.Get)
                    {
                        url.Append('&');
                        AppendPercentEncoded(url, key);
                        url.Append('=');
                        AppendPercentEncoded(url, value);
                    }
                    else
                    {
                        body.Add(new KeyValuePair<string, string>(key, value));
                    }
                }
            }

            var request = CreateRequest(httpMethod, url.ToString(), HttpClient);
            try
            {
                if (useBearer && !string.IsNullOrEmpty(token))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                if (httpMethod == HttpMethod.Post)
                    request.Content = CreateFormContent(body);
                return request;
            }
            catch
            {
                request.Dispose();
                throw;
            }
        }

        internal const string DefaultUserAgent = "OpenVkNetApi/0.5";

        internal static HttpRequestMessage CreateRequest(HttpMethod method, string url, HttpClient client = null)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.CacheControl = new CacheControlHeaderValue { NoCache = true, NoStore = true };
            if (client == null || client.DefaultRequestHeaders.UserAgent.Count == 0)
                request.Headers.TryAddWithoutValidation("User-Agent", DefaultUserAgent);
            return request;
        }

        internal static HttpContent CreateFormContent(IEnumerable<KeyValuePair<string, string>> values)
        {
            var encoded = new System.Text.StringBuilder();
            if (values != null)
            {
                foreach (var pair in values)
                {
                    if (encoded.Length > 0)
                        encoded.Append('&');
                    AppendFormEncoded(encoded, pair.Key ?? string.Empty);
                    encoded.Append('=');
                    AppendFormEncoded(encoded, pair.Value ?? string.Empty);
                }
            }

            var content = new ByteArrayContent(System.Text.Encoding.UTF8.GetBytes(encoded.ToString()));
            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            return content;
        }

        private static void AppendFormEncoded(System.Text.StringBuilder target, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            const int MaxChunkLength = 32766;
            int offset = 0;
            while (offset < value.Length)
            {
                int length = Math.Min(MaxChunkLength, value.Length - offset);
                if (offset + length < value.Length && char.IsHighSurrogate(value[offset + length - 1]))
                    length--;

                target.Append(Uri.EscapeDataString(value.Substring(offset, length)).Replace("%20", "+"));
                offset += length;
            }
        }

        private static void AppendPercentEncoded(System.Text.StringBuilder target, string value)
        {
            if (string.IsNullOrEmpty(value))
                return;

            const int MaxChunkLength = 32766;
            int offset = 0;
            while (offset < value.Length)
            {
                int length = Math.Min(MaxChunkLength, value.Length - offset);
                if (offset + length < value.Length && char.IsHighSurrogate(value[offset + length - 1]))
                    length--;

                target.Append(Uri.EscapeDataString(value.Substring(offset, length)));
                offset += length;
            }
        }

        private static Uri GetServerUri(string baseUrl)
        {
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
                (uri.Scheme != "https" && uri.Scheme != "http") ||
                !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) ||
                !string.IsNullOrEmpty(uri.Fragment))
                throw new InvalidOperationException("The OpenVK base URL must be an absolute HTTP or HTTPS URL.");

            return uri;
        }

        private async Task<JObject> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            using (var response = await HttpClient.SendAsync(request, ct).ConfigureAwait(false))
            {
                string json = response.Content == null ? null : await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return ParseEnvelope(response, json);
            }
        }

        private static JObject ParseEnvelope(HttpResponseMessage response, string json)
        {
            JObject envelope = null;

            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    envelope = ResponseJson.Deserialize<JObject>(json);
                }
                catch (JsonException) when (!response.IsSuccessStatusCode)
                {
                    // An HTTP error can contain a proxy-generated response.
                }
            }

            var error = envelope == null ? null : ResponseJson.GetApiError(envelope);
            if (error != null)
                throw new OvkApiException(error.ErrorCode != 0 ? error.ErrorCode : response.IsSuccessStatusCode ? 0 : (int)response.StatusCode,
                    error.ErrorMessage ?? error.ErrorDescription ?? error.Error ?? "Unknown API error",
                    error.Error, error.ValidationType, error.ValidationSid);

            if (!response.IsSuccessStatusCode)
                throw new OvkApiException((int)response.StatusCode, $"API server error (HTTP {(int)response.StatusCode})");

            return envelope ?? throw new OvkApiException(-1, "Server returned empty response");
        }
    }
}
