using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Account
{
    /// <summary>
    /// Represents push notification settings for an account.
    /// </summary>
    public class AccountPushSettings
    {
        /// <summary>
        /// Unix timestamp until which notifications are disabled (or -1/0).
        /// </summary>
        [JsonProperty("disabled_until")]
        public long? DisabledUntil { get; set; }

        /// <summary>
        /// Whether notification sound is enabled.
        /// </summary>
        [JsonIgnore]
        public int? Sound { get; set; }

        [JsonProperty("sound")]
        private JToken WireSound
        {
            get => Sound.HasValue ? new JValue(Sound.Value) : null;
            set => Sound = value?.Type == JTokenType.Boolean
                ? (value.Value<bool>() ? 1 : 0)
                : value?.Value<int?>();
        }

        /// <summary>
        /// Additional granular push notification settings.
        /// </summary>
        [JsonProperty("settings")]
        public PushSettings Settings { get; set; }
    }
}
