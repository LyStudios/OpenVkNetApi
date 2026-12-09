using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents information required to connect to the Long Poll server.
    /// </summary>
    public class LongPollServerInfo
    {
        private string _server;
        private string _serverLp;

        /// <summary>
        /// Long Poll key.
        /// </summary>
        [JsonProperty("key")]
        public string Key { get; set; }

        /// <summary>
        /// Long Poll server URL (falls back to <see cref="ServerLp"/> when returned via <c>messages.getDiff</c>).
        /// </summary>
        [JsonProperty("server")]
        public string Server
        {
            get => _server ?? _serverLp;
            set => _server = value;
        }

        /// <summary>
        /// Long Poll server URL emitted as <c>server_lp</c> inside <c>messages.getDiff</c> credentials.
        /// </summary>
        [JsonProperty("server_lp")]
        public string ServerLp
        {
            get => _serverLp ?? _server;
            set
            {
                _serverLp = value;
                if (string.IsNullOrEmpty(_server))
                    _server = value;
            }
        }

        /// <summary>
        /// Indicates whether the Long Poll server is currently unavailable (emitted in <c>messages.getDiff</c>).
        /// </summary>
        [JsonProperty("lp_server_unavailable")]
        public bool? LpServerUnavailable { get; set; }

        /// <summary>
        /// Timestamp for the Long Poll request. This is 'ts' from the server-side, and corresponds to 'new_pts' in history.
        /// </summary>
        [JsonProperty("ts")]
        public long Ts { get; set; }

        /// <summary>Cursor for requesting persistent Long Poll event history.</summary>
        [JsonProperty("pts")]
        public long? Pts { get; set; }

        /// <summary>Number of unread conversations reported by the server.</summary>
        [JsonProperty("unread_count")]
        public int? UnreadCount { get; set; }
    }
}
