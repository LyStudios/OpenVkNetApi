using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.RequestParameters.Messages
{
    /// <summary>
    /// Parameters for the messages.edit method.
    /// </summary>
    public class MessagesEditParams
    {
        /// <summary>
        /// The message ID to edit.
        /// </summary>
        [ApiParameter("message_id")]
        public long MessageId { get; set; }

        /// <summary>
        /// The conversation-specific message ID (cmid) to edit.
        /// </summary>
        [ApiParameter("conversation_message_id")]
        public long? ConversationMessageId { get; set; }

        /// <summary>
        /// The new message text.
        /// </summary>
        [ApiParameter("message")]
        public string Message { get; set; } = "";

        /// <summary>
        /// New attachment (e.g., photo_id, video_id).
        /// </summary>
        [ApiParameter("attachment")]
        public string Attachment { get; set; } = "";

        /// <summary>
        /// ID of the peer in the conversation.
        /// </summary>
        [ApiParameter("peer_id")]
        public long PeerId { get; set; } = 0;

        /// <summary>Preserves forwarded messages when editing.</summary>
        [ApiParameter("keep_forward_messages")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool? KeepForwardMessages { get; set; }

        /// <summary>Community ID for a community conversation.</summary>
        [ApiParameter("group_id")]
        public long? GroupId { get; set; }

        /// <summary>Recipient screen name.</summary>
        [ApiParameter("domain")]
        public string Domain { get; set; }

        /// <summary>User ID for a direct conversation.</summary>
        [ApiParameter("user_id")]
        public long? UserId { get; set; }
    }
}
