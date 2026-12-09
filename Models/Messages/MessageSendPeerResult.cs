using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>Outcome of sending a message to one peer.</summary>
    public class MessageSendPeerResult
    {
        /// <summary>Recipient peer ID.</summary>
        [JsonProperty("peer_id")]
        public long PeerId { get; set; }

        /// <summary>Sent message ID, when delivery succeeded.</summary>
        [JsonProperty("message_id")]
        public long? MessageId { get; set; }

        /// <summary>Message ID within the conversation, when available.</summary>
        [JsonProperty("conversation_message_id")]
        public long? ConversationMessageId { get; set; }

        /// <summary>Error returned for this recipient, when delivery failed.</summary>
        [JsonProperty("error")]
        public MessageSendPeerError Error { get; set; }
    }
}
