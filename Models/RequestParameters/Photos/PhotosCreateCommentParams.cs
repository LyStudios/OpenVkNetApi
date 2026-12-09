using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.RequestParameters.Photos
{
    /// <summary>
    /// Parameters for the photos.createComment method.
    /// </summary>
    public class PhotosCreateCommentParams
    {
        /// <summary>
        /// ID of the user or community that owns the photo.
        /// </summary>
        [ApiParameter("owner_id")]
        public int OwnerId { get; set; }

        /// <summary>
        /// Photo ID.
        /// </summary>
        [ApiParameter("photo_id")]
        public int PhotoId { get; set; }

        /// <summary>
        /// The text of the comment.
        /// </summary>
        [ApiParameter("message")]
        public string Message { get; set; } = "";

        /// <summary>
        /// True if the comment is published on behalf of a group.
        /// </summary>
        [ApiParameter("from_group")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool FromGroup { get; set; } = false;

        /// <summary>ID of the parent comment.</summary>
        [ApiParameter("reply_to_comment")]
        public long? ReplyToComment { get; set; }

        /// <summary>Sticker ID to attach to the comment.</summary>
        [ApiParameter("sticker_id")]
        public int? StickerId { get; set; }

        /// <summary>Comma-separated attachment identifiers.</summary>
        [ApiParameter("attachments")]
        public string Attachments { get; set; }
    }
}
