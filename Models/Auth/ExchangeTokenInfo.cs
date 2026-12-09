using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Users;

namespace OpenVkNetApi.Models.Auth
{
    /// <summary>
    /// Represents exchange token info for multi-account login.
    /// </summary>
    public class ExchangeTokenInfo
    {
        /// <summary>
        /// Notification counter for the account.
        /// </summary>
        [JsonProperty("notification_counter")]
        public int NotificationCounter { get; set; }

        /// <summary>
        /// User profile information.
        /// </summary>
        [JsonProperty("profile")]
        public User Profile { get; set; }

        /// <summary>Error payload associated with this exchange token, if any.</summary>
        [JsonProperty("error")]
        public JToken Error { get; set; }

        /// <summary>Token tier returned by <c>auth.getExchangeTokensInfo</c>.</summary>
        [JsonProperty("tier")]
        public int Tier { get; set; }
    }
}
