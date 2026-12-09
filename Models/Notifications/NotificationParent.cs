using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Notifications
{
    /// <summary>
    /// Represents the polymorphic parent object (post, photo, video, note, topic, comment, club, or user) for a notification.
    /// </summary>
    public class NotificationParent
    {
        /// <summary>Object ID.</summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>Object owner ID.</summary>
        [JsonProperty("owner_id")]
        public int OwnerId { get; set; }

        /// <summary>Target wall owner ID on post parents.</summary>
        [JsonProperty("to_id")]
        public int? ToId { get; set; }

        /// <summary>Author ID on post parents.</summary>
        [JsonProperty("from_id")]
        public int? FromId { get; set; }

        /// <summary>Text or description of the object.</summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>Date of object creation in Unix time.</summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>Related post ID if the object is on a wall.</summary>
        [JsonProperty("post_id")]
        public int? PostId { get; set; }

        /// <summary>Attachments on post parents.</summary>
        [JsonProperty("attachments")]
        [JsonConverter(typeof(AttachmentJsonConverter))]
        public List<Attachment> Attachments { get; set; }

        /// <summary>Original post owner ID on repost parents.</summary>
        [JsonProperty("copy_owner_id")]
        public int? CopyOwnerId { get; set; }

        /// <summary>Original post ID on repost parents.</summary>
        [JsonProperty("copy_post_id")]
        public int? CopyPostId { get; set; }

        /// <summary>Album ID on photo parents.</summary>
        [JsonProperty("aid")]
        public int? Aid { get; set; }

        /// <summary>Standard photo URL on photo parents.</summary>
        [JsonProperty("src")]
        public string Src { get; set; }

        /// <summary>Large photo URL on photo parents.</summary>
        [JsonProperty("src_big")]
        public string SrcBig { get; set; }

        /// <summary>Small photo URL on photo parents.</summary>
        [JsonProperty("src_small")]
        public string SrcSmall { get; set; }

        /// <summary>Creation timestamp on photo or topic parents.</summary>
        [JsonProperty("created")]
        public long? Created { get; set; }

        /// <summary>Title on video, note, or topic parents.</summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>Description on video parents.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>Duration in seconds on video parents.</summary>
        [JsonProperty("duration")]
        public int? Duration { get; set; }

        /// <summary>Link URL on video parents.</summary>
        [JsonProperty("link")]
        public string Link { get; set; }

        /// <summary>Preview image URL on video parents.</summary>
        [JsonProperty("image")]
        public string Image { get; set; }

        /// <summary>View count on video parents.</summary>
        [JsonProperty("views")]
        public int? Views { get; set; }

        /// <summary>Player URL on video parents.</summary>
        [JsonProperty("player")]
        public string Player { get; set; }

        /// <summary>Note ID alias on note parents.</summary>
        [JsonProperty("nid")]
        public int? Nid { get; set; }

        /// <summary>Comments count on note or topic parents.</summary>
        [JsonProperty("comments")]
        public int? Comments { get; set; }

        /// <summary>Whether comments are allowed on note parents.</summary>
        [JsonProperty("can_comment")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanComment { get; set; }

        /// <summary>View URL on note parents.</summary>
        [JsonProperty("view_url")]
        public string ViewUrl { get; set; }

        /// <summary>Topic ID alias on board topic parents.</summary>
        [JsonProperty("tid")]
        public int? Tid { get; set; }

        /// <summary>Creator ID on board topic parents.</summary>
        [JsonProperty("created_by")]
        public int? CreatedBy { get; set; }

        /// <summary>Last update timestamp on board topic parents.</summary>
        [JsonProperty("updated")]
        public long? Updated { get; set; }

        /// <summary>Last updater ID on board topic parents.</summary>
        [JsonProperty("updated_by")]
        public int? UpdatedBy { get; set; }

        /// <summary>Whether the topic, group, or user profile is closed.</summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsClosed { get; set; }

        /// <summary>Whether the board topic is pinned.</summary>
        [JsonProperty("is_fixed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsFixed { get; set; }

        /// <summary>Entity type on topic or group parents (e.g. <c>"topic"</c>, <c>"group"</c>).</summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>Nested post object on <c>reply_comment</c> notifications.</summary>
        [JsonProperty("post")]
        public NotificationParent Post { get; set; }

        /// <summary>Nested photo object on <c>reply_comment_photo</c> notifications (or legacy photo URL string on clubs).</summary>
        [JsonProperty("photo")]
        public JToken Photo { get; set; }

        /// <summary>Nested video object on <c>reply_comment_video</c> notifications.</summary>
        [JsonProperty("video")]
        public NotificationParent Video { get; set; }

        /// <summary>Community name on group parents (e.g. <c>make_you_admin</c>).</summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>Community screen name on group parents.</summary>
        [JsonProperty("screen_name")]
        public string ScreenName { get; set; }

        /// <summary>Whether the user is a member of the group parent.</summary>
        [JsonProperty("is_member")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMember { get; set; }

        /// <summary>Whether the user is an administrator of the group parent.</summary>
        [JsonProperty("is_admin")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsAdmin { get; set; }

        /// <summary>Deactivation status on user or group parents, or <c>null</c> for active entities.</summary>
        [JsonProperty("deactivated")]
        [JsonConverter(typeof(DeactivatedConverter))]
        public string Deactivated { get; set; }

        /// <summary>Whether the closed user or group parent is accessible.</summary>
        [JsonProperty("can_access_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanAccessClosed { get; set; }

        /// <summary>Whether the current user is blocked by the group parent.</summary>
        [JsonProperty("is_me_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMeBlocked { get; set; }

        /// <summary>Whether messages from the group parent are blocked.</summary>
        [JsonProperty("is_messages_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMessagesBlocked { get; set; }

        /// <summary>Whether the current user can message the group parent.</summary>
        [JsonProperty("can_message")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanMessage { get; set; }

        /// <summary>User first name on user parents (e.g. <c>sent_gift</c>, <c>voices_transfer</c>, <c>up_rating</c>).</summary>
        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        /// <summary>User last name on user parents.</summary>
        [JsonProperty("last_name")]
        public string LastName { get; set; }

        /// <summary>Rating delta and optional message string emitted on <c>up_rating</c> notifications.</summary>
        [JsonProperty("count")]
        public string Count { get; set; }
    }
}
