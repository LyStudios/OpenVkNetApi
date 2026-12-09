using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Auth
{
    /// <summary>
    /// Represents an individual user exchange token entry returned by <c>auth.getExchangeToken</c>.
    /// </summary>
    public class UserExchangeToken
    {
        /// <summary>Identifier of the user associated with the exchange token.</summary>
        [JsonProperty("user_id")]
        public long UserId { get; set; }

        /// <summary>Exchange token string.</summary>
        [JsonProperty("common_token")]
        public string CommonToken { get; set; }

        /// <summary>Optional tier token payload returned by the server.</summary>
        [JsonProperty("tier_tokens")]
        public JToken TierTokens { get; set; }
    }
}
