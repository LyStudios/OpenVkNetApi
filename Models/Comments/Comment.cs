using Newtonsoft.Json;
using System.Collections.Generic;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Comments
{
    /// <summary>
    /// Represents a base comment model.
    /// </summary>
    public class Comment
    {
        /// <summary>
        /// The comment ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The ID of the user or community who posted the comment.
        /// </summary>
        [JsonProperty("from_id")]
        public int FromId { get; set; }

        /// <summary>
        /// The date when the comment was posted, in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>
        /// The text of the comment.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// A list of attachments to the comment.
        /// </summary>
        [JsonProperty("attachments")]
        [JsonConverter(typeof(AttachmentJsonConverter))]
        public List<Attachment> Attachments { get; set; }

        /// <summary>
        /// A stack of parent comment IDs for replies.
        /// </summary>
        [JsonProperty("parents_stack")]
        public List<int> ParentsStack { get; set; }

        /// <summary>
        /// Identifier of the parent comment being replied to, if any.
        /// </summary>
        [JsonProperty("reply_to_comment")]
        public int? ReplyToComment { get; set; }

        /// <summary>
        /// Top-level likes count emitted alongside <see cref="UserLikes"/> and <see cref="CanLike"/>
        /// on board and photo comments when <c>need_likes</c> is enabled.
        /// </summary>
        [JsonProperty("count")]
        public int? LikesCount { get; set; }

        /// <summary>
        /// Indicates if the current user has liked this comment.
        /// </summary>
        [JsonProperty("user_likes")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? UserLikes { get; set; }

        /// <summary>
        /// Indicates if the current user can like this comment.
        /// </summary>
        [JsonProperty("can_like")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanLike { get; set; }
    }
}
