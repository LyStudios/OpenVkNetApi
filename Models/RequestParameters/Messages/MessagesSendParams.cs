using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.RequestParameters.Messages
{
    /// <summary>
    /// Parameters for the messages.send method.
    /// </summary>
    public class MessagesSendParams
    {
        /// <summary>
        /// User ID.
        /// </summary>
        [ApiParameter("user_id")]
        public long? UserId { get; set; }

        /// <summary>
        /// Peer ID.
        /// </summary>
        [ApiParameter("peer_id")]
        public long? PeerId { get; set; }

        /// <summary>
        /// Unique random ID to prevent duplicate message sending.
        /// </summary>
        [ApiParameter("random_id")]
        public long? RandomId { get; set; }

        /// <summary>
        /// User's domain name.
        /// </summary>
        [ApiParameter("domain")]
        public string Domain { get; set; }

        /// <summary>
        /// Chat ID.
        /// </summary>
        [ApiParameter("chat_id")]
        public long? ChatId { get; set; }

        /// <summary>
        /// Comma-separated list of user IDs to send a message to.
        /// </summary>
        [ApiParameter("user_ids")]
        public string UserIds { get; set; }

        /// <summary>
        /// Message text.
        /// </summary>
        [ApiParameter("message")]
        public string Message { get; set; }

        /// <summary>
        /// Sticker ID.
        /// </summary>
        [ApiParameter("sticker_id")]
        public int? StickerId { get; set; }

        /// <summary>
        /// A special flag to prevent reporting about online activity.
        /// </summary>
        [ApiParameter("forGodSakePleaseDoNotReportAboutMyOnlineActivity")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool ForGodSakePleaseDoNotReportAboutMyOnlineActivity { get; set; } = false;

        /// <summary>
        /// Attachment (e.g., photo_id, video_id).
        /// </summary>
        [ApiParameter("attachment")]
        public string Attachment { get; set; }

        /// <summary>Community ID for a community conversation.</summary>
        [ApiParameter("group_id")]
        public long? GroupId { get; set; }

        /// <summary>Sets the unnoticed flag for the outgoing message.</summary>
        [ApiParameter("unnoticed")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool? Unnoticed { get; set; }

        /// <summary>Legacy alternative to random_id.</summary>
        [ApiParameter("guid")]
        public long? Guid { get; set; }

        /// <summary>ID of the message being replied to.</summary>
        [ApiParameter("reply_to")]
        public long? ReplyTo { get; set; }

        /// <summary>Comma-separated IDs of messages to forward.</summary>
        [ApiParameter("forward_messages")]
        public string ForwardMessages { get; set; }

        /// <summary>JSON forwarding descriptor.</summary>
        [ApiParameter("forward")]
        public string Forward { get; set; }

        /// <summary>Latitude of the attached location.</summary>
        [ApiParameter("lat")]
        public double? Latitude { get; set; }

        /// <summary>Longitude of the attached location.</summary>
        [ApiParameter("long")]
        public double? Longitude { get; set; }
    }
}
