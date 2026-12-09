using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using OpenVkNetApi.Models.Attachments;
using OpenVkNetApi.Models.Photos;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents a post on a wall or in the newsfeed.
    /// </summary>
    public class Post
    {
        /// <summary>
        /// The post ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The ID of the author of the post.
        /// </summary>
        [JsonProperty("from_id")]
        public int FromId { get; set; }

        /// <summary>
        /// The ID of the owner of the wall or post.
        /// </summary>
        [JsonProperty("owner_id")]
        public int OwnerId { get; set; }

        /// <summary>
        /// Legacy alias of <see cref="OwnerId"/> emitted by OpenVK wall endpoints.
        /// </summary>
        [JsonProperty("to_id")]
        public int? ToId { get; set; }

        /// <summary>
        /// The date when the post was published, in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>
        /// The type of the post (e.g., "post", "copy", "reply").
        /// </summary>
        [JsonProperty("post_type")]
        public string PostType { get; set; }

        /// <summary>
        /// The text content of the post.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// A list of previous posts in the copy history (for reposts).
        /// </summary>
        [JsonProperty("copy_history")]
        public List<Post> CopyHistory { get; set; }

        /// <summary>
        /// Indicates if the current user can edit the post.
        /// </summary>
        [JsonProperty("can_edit")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanEdit { get; set; }

        /// <summary>
        /// Indicates if the current user can delete the post.
        /// </summary>
        [JsonProperty("can_delete")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanDelete { get; set; }

        /// <summary>
        /// Indicates if the current user can pin the post.
        /// </summary>
        [JsonProperty("can_pin")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPin { get; set; }

        /// <summary>
        /// Indicates if the current user can archive the post.
        /// </summary>
        [JsonProperty("can_archive")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanArchive { get; set; }

        /// <summary>
        /// Indicates if the post is archived.
        /// </summary>
        [JsonProperty("is_archived")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsArchived { get; set; }

        /// <summary>
        /// Indicates if the post is pinned.
        /// </summary>
        [JsonProperty("is_pinned")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsPinned { get; set; }

        /// <summary>
        /// Indicates if the post contains explicit content.
        /// </summary>
        [JsonProperty("is_explicit")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsExplicit { get; set; }

        /// <summary>
        /// A list of attachments to the post (e.g., photos, videos, documents).
        /// </summary>
        [JsonProperty("attachments")]
        [JsonConverter(typeof(AttachmentJsonConverter))]
        public List<Attachment> Attachments { get; set; }

        /// <summary>
        /// Information about the source of the post.
        /// </summary>
        [JsonProperty("post_source")]
        public PostSource PostSource { get; set; }

        /// <summary>
        /// Information about comments on the post.
        /// </summary>
        [JsonProperty("comments")]
        public CommentsInfo Comments { get; set; }

        /// <summary>
        /// Information about likes on the post.
        /// </summary>
        [JsonProperty("likes")]
        public LikesInfo Likes { get; set; }

        /// <summary>
        /// Information about reposts of the post.
        /// </summary>
        [JsonProperty("reposts")]
        public RepostsInfo Reposts { get; set; }

        /// <summary>
        /// View count metadata for the post, when available.
        /// </summary>
        [JsonProperty("views")]
        public PostViews Views { get; set; }

        /// <summary>
        /// Copyright link or display name extracted from <see cref="CopyrightInfo"/> for backwards compatibility.
        /// </summary>
        [JsonIgnore]
        public string Copyright { get; set; }

        /// <summary>
        /// Structured copyright / source attribution object returned by OpenVK.
        /// </summary>
        [JsonIgnore]
        public PostCopyright CopyrightInfo { get; set; }

        [JsonProperty("copyright")]
        private JToken WireCopyright
        {
            get => CopyrightInfo != null
                ? ResponseJson.FromObject(CopyrightInfo)
                : (Copyright != null ? JValue.CreateString(Copyright) : null);
            set
            {
                if (value == null || value.Type == JTokenType.Null)
                {
                    Copyright = null;
                    CopyrightInfo = null;
                    return;
                }

                if (value is JObject obj)
                {
                    CopyrightInfo = ResponseJson.Convert<PostCopyright>(obj);
                    Copyright = !string.IsNullOrEmpty(CopyrightInfo?.Link) ? CopyrightInfo.Link : CopyrightInfo?.Name;
                    return;
                }

                if (value.Type == JTokenType.String)
                {
                    var text = (string)value;
                    Copyright = text;
                    CopyrightInfo = string.IsNullOrEmpty(text) ? null : new PostCopyright { Link = text, Name = text };
                    return;
                }

                Copyright = null;
                CopyrightInfo = null;
            }
        }

        /// <summary>
        /// The ID of the user who signed the post (if applicable).
        /// </summary>
        [JsonProperty("signer_id")]
        public int? SignerId { get; set; }

        /// <summary>
        /// Indicates if this is the final post in a series.
        /// </summary>
        [JsonProperty("final_post")]
        public int? FinalPost { get; set; }

        /// <summary>
        /// Geographic information attached to the post.
        /// </summary>
        [JsonProperty("geo")]
        public Geo Geo { get; set; }

        /// <summary>
        /// The type of newsfeed item (usually "post").
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// The ID of the news source (user or community).
        /// </summary>
        [JsonProperty("source_id")]
        public int? SourceId { get; set; }

        /// <summary>
        /// Alternate or legacy post ID.
        /// </summary>
        [JsonProperty("post_id")]
        public int? PostId { get; set; }

        /// <summary>
        /// Photos collection attached to photo-type newsfeed entries (<c>newsfeed.get</c> with <c>filters=photo</c>).
        /// </summary>
        [JsonProperty("photos")]
        public Collection<Photo> Photos { get; set; }

        /// <summary>
        /// Legacy owner ID of the original post for reposts.
        /// </summary>
        [JsonProperty("copy_owner_id")]
        public int? CopyOwnerId { get; set; }

        /// <summary>
        /// Legacy post ID of the original post for reposts.
        /// </summary>
        [JsonProperty("copy_post_id")]
        public int? CopyPostId { get; set; }

        /// <summary>
        /// Legacy text of the original post for reposts.
        /// </summary>
        [JsonProperty("copy_text")]
        public string CopyText { get; set; }

        /// <summary>
        /// Legacy publication Unix timestamp of the original post for reposts.
        /// </summary>
        [JsonProperty("copy_date")]
        public long? CopyDate { get; set; }

        /// <summary>
        /// Author display name emitted on wall post attachments.
        /// </summary>
        [JsonProperty("author_name")]
        public string AuthorName { get; set; }

        /// <summary>
        /// Author avatar URL emitted on wall post attachments.
        /// </summary>
        [JsonProperty("author_avatar")]
        public string AuthorAvatar { get; set; }

        /// <summary>
        /// Attachment grid layout metadata emitted on wall post attachments.
        /// </summary>
        [JsonProperty("layout")]
        public JObject Layout { get; set; }
    }
}
