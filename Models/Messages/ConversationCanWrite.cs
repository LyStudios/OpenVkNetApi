using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Describes whether the current user can write to a conversation.
    /// </summary>
    public class ConversationCanWrite
    {
        /// <summary>
        /// Indicates if writing is allowed.
        /// </summary>
        [JsonProperty("allowed")]
        public bool Allowed { get; set; }

        /// <summary>
        /// Error/restriction reason code when <see cref="Allowed"/> is <c>false</c> (for example, 18, 900, 901, 902, 915, 916, 917).
        /// </summary>
        [JsonProperty("reason")]
        public int? Reason { get; set; }
    }
}
