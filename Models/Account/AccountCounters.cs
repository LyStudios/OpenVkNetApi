using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Account
{
    /// <summary>
    /// Represents the response from <c>account.getCounters</c>.
    /// Used in <see cref="OpenVkNetApi.Methods.Account.GetCountersAsync"/>.
    /// Contains various counters for the current user.
    /// </summary>
    public class AccountCounters
    {
        /// <summary>
        /// Number of new friend requests.
        /// </summary>
        [JsonProperty("friends")]
        public int? Friends { get; set; }

        /// <summary>
        /// Number of unread notifications.
        /// </summary>
        [JsonProperty("notifications")]
        public int? Notifications { get; set; }

        /// <summary>
        /// Number of unread private messages.
        /// </summary>
        [JsonProperty("messages")]
        public int? Messages { get; set; }

        /// <summary>Number of photo notifications or tags (returned in <c>execute.getUserInfo</c>).</summary>
        [JsonProperty("photos")]
        public int? Photos { get; set; }

        /// <summary>Number of video notifications or tags (returned in <c>execute.getUserInfo</c>).</summary>
        [JsonProperty("videos")]
        public int? Videos { get; set; }

        /// <summary>Number of group invitations (returned in <c>execute.getUserInfo</c>).</summary>
        [JsonProperty("groups")]
        public int? Groups { get; set; }

        /// <summary>Number of SDK notifications (returned in <c>execute.getUserInfo</c>).</summary>
        [JsonProperty("sdk")]
        public int? Sdk { get; set; }

        /// <summary>Number of application requests (returned in <c>execute.getUserInfo</c>).</summary>
        [JsonProperty("app_requests")]
        public int? AppRequests { get; set; }
    }
}
