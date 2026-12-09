using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Notifications
{
    /// <summary>
    /// Represents feedback information (e.g. comment, like, post, or actor profile) attached to a notification.
    /// </summary>
    public class NotificationFeedback
    {
        /// <summary>
        /// Feedback target ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// ID of the user who performed the action.
        /// </summary>
        [JsonProperty("from_id")]
        public int FromId { get; set; }

        /// <summary>Owner ID of the post or comment in feedback payloads.</summary>
        [JsonProperty("owner_id")]
        public int? OwnerId { get; set; }

        /// <summary>Target wall owner ID emitted on wall/mention post feedback payloads.</summary>
        [JsonProperty("to_id")]
        public int? ToId { get; set; }

        /// <summary>
        /// Text associated with the feedback (e.g. comment text).
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// Date of the feedback event in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>Actor count emitted for aggregated feedback such as <c>like_post</c>.</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>Actor items emitted for aggregated feedback such as <c>like_post</c>.</summary>
        [JsonProperty("items")]
        public List<NotificationFeedbackItem> Items { get; set; }

        /// <summary>Attachments on post feedback payloads.</summary>
        [JsonProperty("attachments")]
        [JsonConverter(typeof(AttachmentJsonConverter))]
        public List<Attachment> Attachments { get; set; }

        /// <summary>Original post owner ID on repost feedback payloads.</summary>
        [JsonProperty("copy_owner_id")]
        public int? CopyOwnerId { get; set; }

        /// <summary>Original post ID on repost feedback payloads.</summary>
        [JsonProperty("copy_post_id")]
        public int? CopyPostId { get; set; }

        /// <summary>Actor first name when feedback is a user profile (e.g. <c>comment_post</c>).</summary>
        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        /// <summary>Actor last name when feedback is a user profile.</summary>
        [JsonProperty("last_name")]
        public string LastName { get; set; }

        /// <summary>Deactivation status when feedback is a user profile, or <c>null</c> for active users.</summary>
        [JsonProperty("deactivated")]
        [JsonConverter(typeof(DeactivatedConverter))]
        public string Deactivated { get; set; }

        /// <summary>Whether the actor's profile is closed when feedback is a user profile.</summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsClosed { get; set; }
    }
}
