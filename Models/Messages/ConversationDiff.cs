using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents per-conversation state deltas inside <see cref="ConversationDiffInfo"/>.
    /// </summary>
    public class ConversationDiff
    {
        /// <summary>Conversation peer ID.</summary>
        [JsonProperty("peer_id")]
        public long PeerId { get; set; }

        /// <summary>Last incoming read conversation message ID.</summary>
        [JsonProperty("in_read_cmid")]
        public long InReadCmid { get; set; }

        /// <summary>Last outgoing read conversation message ID.</summary>
        [JsonProperty("out_read_cmid")]
        public long OutReadCmid { get; set; }

        /// <summary>Unread message count.</summary>
        [JsonProperty("unread_count")]
        public int UnreadCount { get; set; }

        /// <summary>Major sort ID.</summary>
        [JsonProperty("sort_major_id")]
        public long SortMajorId { get; set; }

        /// <summary>Minor sort ID.</summary>
        [JsonProperty("sort_minor_id")]
        public long SortMinorId { get; set; }

        /// <summary>Identifiers of newly added messages in the conversation.</summary>
        [JsonProperty("new_msgs")]
        public ConversationDiffNewMessages NewMsgs { get; set; }
    }
}
