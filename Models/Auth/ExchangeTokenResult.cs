using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Auth
{
    /// <summary>
    /// Represents the exchange token result returned by <c>auth.getExchangeToken</c>.
    /// </summary>
    public class ExchangeTokenResult
    {
        private string _token;

        /// <summary>
        /// Generated exchange token string (falls back to the first entry in <see cref="UsersExchangeTokens"/> when not emitted at top level).
        /// </summary>
        [JsonProperty("token")]
        public string Token
        {
            get => _token ?? (UsersExchangeTokens != null && UsersExchangeTokens.Count > 0 ? UsersExchangeTokens[0]?.CommonToken : null);
            set => _token = value;
        }

        /// <summary>
        /// List of per-user exchange token entries returned by OpenVK's <c>auth.getExchangeToken</c>.
        /// </summary>
        [JsonProperty("users_exchange_tokens")]
        public List<UserExchangeToken> UsersExchangeTokens { get; set; }
    }
}
