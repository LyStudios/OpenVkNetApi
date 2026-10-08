using Newtonsoft.Json;
using OpenVkNetApi.Methods;
using OpenVkNetApi.Models;
using OpenVkNetApi.Services;
using OpenVkNetApi.Utils;
using System;
using System.Collections.Generic;
using System.Net.Http;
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

        /// <summary>
        /// Gets the base URL of the API.
        /// </summary>
        public string BaseUrl => _baseUrl;

        /// <summary>
        /// The authorization token used for API requests.
        /// </summary>
        public string AccessToken { get; private set; }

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
            _baseUrl = baseUrl.Trim().TrimEnd('/');
            HttpClient = httpClient ?? new HttpClient();

            try
            {
                HttpClient.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue
                {
                    NoCache = true,
                    NoStore = true
                };
                HttpClient.DefaultRequestHeaders.IfModifiedSince = DateTimeOffset.UtcNow;
            }
            catch { }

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
            Friends = new Friends(this);
            Gifts = new Gifts(this);
            Groups = new Groups(this);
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
        /// <exception cref="ArgumentException">Thrown if the token is null or empty.</exception>
        public void SetAccessToken(string token)
        {
            AccessToken = token;
        }

        public void SetBaseUrl(string baseUrl)
        {
            if (!string.IsNullOrWhiteSpace(baseUrl))
            {
                _baseUrl = baseUrl.Trim().TrimEnd('/');
            }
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
                return "https:" + url;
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
        public async Task<Models.Auth.Auth> AuthorizeAsync(
            string username,
            string password,
            string clientName = "OpenVkNetApi",
            string twoFactorCode = null,
            CancellationToken ct = default)
        {
            var url = $"{_baseUrl}/token";
            var values = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("username", username),
                new KeyValuePair<string, string>("password", password),
                new KeyValuePair<string, string>("grant_type", "password"),
                new KeyValuePair<string, string>("client_name", clientName ?? "OpenVkNetApi")
            };

            if (!string.IsNullOrEmpty(twoFactorCode))
                values.Add(new KeyValuePair<string, string>("code", twoFactorCode));

            HttpResponseMessage response;

            try
            {
                response = await HttpClient.PostAsync(url, new FormUrlEncodedContent(values), ct);
            }
            catch (OperationCanceledException)
            {
                throw; // Re-throw cancellation
            }
            catch (Exception ex)
            {
                throw new HttpRequestException("Failed to send request", ex);
            }

            string json = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(json) || json.TrimStart().StartsWith("<") || !response.IsSuccessStatusCode)
            {
                var snippet = string.IsNullOrEmpty(json) ? "empty" : (json.Length > 500 ? json.Substring(0, 500) : json);
                if (!response.IsSuccessStatusCode && !json.TrimStart().StartsWith("{"))
                {
                    throw new OvkApiException(-1, string.Format("Server error (HTTP {0}) at {1}: {2}", (int)response.StatusCode, url, snippet));
                }
            }

            if (!response.IsSuccessStatusCode)
            {
                var err = TryParseApiError(json);
                throw new OvkApiException(err?.ErrorCode ?? (int)response.StatusCode, err?.ErrorMessage ?? response.ReasonPhrase);
            }

            var apiError = TryParseApiError(json);
            if (apiError != null && apiError.ErrorCode != 0)
                throw new OvkApiException(apiError.ErrorCode, apiError.ErrorMessage ?? "Unknown API error");

            var data = JsonConvert.DeserializeObject<Models.Auth.Auth>(json);
            if (data == null || string.IsNullOrEmpty(data.AccessToken))
                throw new OvkApiException(-1, "Server returned empty authorization response");

            AccessToken = data.AccessToken;
            return data;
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
        private async Task<T> CallApiInternalAsync<T>(HttpMethod httpMethod, string method, Dictionary<string, string> parameters, CancellationToken ct)
        {
            string cleanMethod = method.Trim();
            bool requireAuth = !AllowAnonymousAttribute.IsAnonymous(cleanMethod);

            if (requireAuth && string.IsNullOrEmpty(AccessToken))
                throw new InvalidOperationException(string.Format("API is not authorized. Method '{0}' requires authorization. Call AuthorizeAsync() first.", cleanMethod));

            string cleanBase = _baseUrl.Trim().TrimEnd('/');
            string cleanToken = AccessToken?.Trim() ?? "";

            string methodPath = cleanMethod;
            if (!cleanBase.Contains("/method") && !cleanMethod.Contains("method/"))
            {
                methodPath = "method/" + cleanMethod;
            }

            System.Text.StringBuilder urlBuilder = new System.Text.StringBuilder();
            urlBuilder.Append(cleanBase);
            urlBuilder.Append("/");
            urlBuilder.Append(methodPath);

            bool hasParams = false;
            if (!string.IsNullOrEmpty(cleanToken))
            {
                urlBuilder.Append("?access_token=");
                urlBuilder.Append(Uri.EscapeDataString(cleanToken));
                hasParams = true;
            }

            urlBuilder.Append(hasParams ? "&" : "?");
            urlBuilder.Append("v=");
            urlBuilder.Append(ApiVersion);
            hasParams = true;

            if (httpMethod == HttpMethod.Get && parameters != null)
            {
                foreach (var p in parameters)
                {
                    if (string.Equals(p.Key.Trim(), "v", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(p.Key.Trim(), "access_token", StringComparison.OrdinalIgnoreCase))
                        continue;

                    urlBuilder.Append(hasParams ? "&" : "?");
                    hasParams = true;
                    urlBuilder.Append(p.Key.Trim());
                    urlBuilder.Append("=");
                    urlBuilder.Append(Uri.EscapeDataString(p.Value ?? ""));
                }
            }

            string url = urlBuilder.ToString();

            int maxAttempts = 3;
            int attempt = 0;

            while (true)
            {
                attempt++;
                HttpResponseMessage response = null;
                string json = null;

                try
                {
                    if (httpMethod == HttpMethod.Get)
                    {
                        response = await HttpClient.GetAsync(url, ct);
                    }
                    else
                    {
                        var content = parameters != null ? new FormUrlEncodedContent(parameters) : null;
                        response = await HttpClient.PostAsync(url, content, ct);
                    }

                    json = await response.Content.ReadAsStringAsync();
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    if (attempt >= maxAttempts)
                        throw new HttpRequestException(string.Format("Failed to send {0} request to {1} after {2} attempts", httpMethod, url, attempt), ex);

                    await Task.Delay(1000 * attempt, ct);
                    continue;
                }

                bool isRetryableStatus = response.StatusCode == System.Net.HttpStatusCode.NotFound ||
                                       (int)response.StatusCode >= 500;

                if (string.IsNullOrWhiteSpace(json) || json.TrimStart().StartsWith("<") || !response.IsSuccessStatusCode)
                {
                    var snippet = string.IsNullOrEmpty(json) ? "empty" : (json.Length > 500 ? json.Substring(0, 500) : json);

                    if (isRetryableStatus && attempt < maxAttempts)
                    {
                        await Task.Delay(1000 * attempt, ct);
                        continue;
                    }

                    if (!response.IsSuccessStatusCode && (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{")))
                    {
                        throw new OvkApiException(-1, string.Format("Server error (HTTP {0}) at {1}: {2}", (int)response.StatusCode, url, snippet));
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    var err = TryParseApiError(json);
                    int code = (err != null && err.ErrorCode != 0) ? err.ErrorCode : (int)response.StatusCode;
                    string message = err?.ErrorMessage ?? err?.ErrorDescription ?? err?.Error ?? response.ReasonPhrase;
                    throw new OvkApiException(code, message);
                }

                var apiError = TryParseApiError(json);
                if (apiError != null)
                {
                    string message = apiError.ErrorMessage ?? apiError.ErrorDescription ?? apiError.Error ?? "Unknown API error";
                    throw new OvkApiException(apiError.ErrorCode, message);
                }

                var wrapper = JsonConvert.DeserializeObject<ApiResponseWrapper<T>>(json);
                if (wrapper == null || wrapper.Response == null)
                    throw new OvkApiException(-1, "Server returned empty response");

                return wrapper.Response;
            }
        }

        /// <summary>
        /// Attempts to deserialize an API error from a JSON string.
        /// </summary>
        /// <param name="json">The JSON response string.</param>
        /// <returns>An <see cref="ApiError"/> object, or null if parsing fails or response is not an error.</returns>
        private static ApiError TryParseApiError(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            try
            {
                var err = JsonConvert.DeserializeObject<ApiError>(json);
                if (err != null && (err.ErrorCode != 0 || !string.IsNullOrEmpty(err.ErrorMessage) || !string.IsNullOrEmpty(err.Error)))
                    return err;
            }
            catch
            {
            }

            return null;
        }
    }
}
