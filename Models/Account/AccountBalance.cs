using System;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Account
{
    /// <summary>
    /// Represents the response from <c>account.getBalance</c> or <c>account.sendVotes</c>.
    /// Used in <see cref="OpenVkNetApi.Methods.Account.GetBalanceAsync"/> and <see cref="OpenVkNetApi.Methods.Account.SendVotesAsync"/>.
    /// </summary>
    public class AccountBalance
    {
        /// <summary>
        /// The current balance of votes truncated to an integer for backwards compatibility.
        /// Use <see cref="ExactVotes"/> when the instance uses fractional balances.
        /// </summary>
        [JsonIgnore]
        public int Votes { get; set; }

        /// <summary>
        /// The exact floating-point balance of votes returned by OpenVK.
        /// </summary>
        [JsonIgnore]
        public double ExactVotes { get; set; }

        [JsonProperty("votes")]
        private JToken WireVotes
        {
            get => ExactVotes != 0d ? (JToken)new JValue(ExactVotes) : new JValue(Votes);
            set
            {
                if (value == null || value.Type == JTokenType.Null)
                {
                    Votes = 0;
                    ExactVotes = 0d;
                    return;
                }

                double parsed;
                if (value.Type == JTokenType.Integer || value.Type == JTokenType.Float)
                {
                    parsed = Convert.ToDouble(((JValue)value).Value, CultureInfo.InvariantCulture);
                }
                else if (!double.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
                {
                    return;
                }

                ExactVotes = parsed;
                if (parsed >= int.MaxValue)
                    Votes = int.MaxValue;
                else if (parsed <= int.MinValue)
                    Votes = int.MinValue;
                else
                    Votes = (int)parsed;
            }
        }
    }
}
