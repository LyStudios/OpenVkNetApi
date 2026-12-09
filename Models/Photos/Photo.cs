using Newtonsoft.Json;
using System.Collections.Generic;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Photos
{
    /// <summary>
    /// Represents a photo entity returned by the API.
    /// Contains both modern and legacy fields for maximum compatibility.
    /// </summary>
    public class Photo
    {
        /// <summary>
        /// Legacy photo identifier used in older API methods.
        /// Usually duplicates <see cref="Id"/>.
        /// </summary>
        [JsonProperty("pid")]
        public int? PhotoId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier of the photo.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the access key for private photos (required for message attachments).
        /// </summary>
        [JsonProperty("access_key")]
        public string AccessKey { get; set; }

        /// <summary>
        /// Legacy album identifier.
        /// Prefer <see cref="AlbumId"/> when available.
        /// </summary>
        [JsonProperty("aid")]
        public int? Aid { get; set; }

        /// <summary>
        /// Gets or sets the album identifier the photo belongs to.
        /// </summary>
        [JsonProperty("album_id")]
        public int? AlbumId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the photo owner.
        /// </summary>
        [JsonProperty("owner_id")]
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who uploaded the photo.
        /// May differ from <see cref="OwnerId"/>.
        /// </summary>
        [JsonProperty("user_id")]
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the upload date in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>
        /// Gets or sets the creation timestamp in Unix time.
        /// Often identical to <see cref="Date"/>.
        /// </summary>
        [JsonProperty("created")]
        public long Created { get; set; }

        /// <summary>
        /// Gets or sets the original photo width in pixels.
        /// </summary>
        [JsonProperty("width")]
        public int? Width { get; set; }

        /// <summary>
        /// Gets or sets the original photo height in pixels.
        /// </summary>
        [JsonProperty("height")]
        public int? Height { get; set; }

        /// <summary>
        /// URL of the 75px thumbnail copy.
        /// Legacy size field.
        /// </summary>
        [JsonProperty("photo_75")]
        public string Photo75 { get; set; }

        /// <summary>
        /// Alternative small preview URL (legacy alias).
        /// </summary>
        [JsonProperty("src_small")]
        public string SrcSmall { get; set; }

        /// <summary>
        /// URL of the ~130px preview copy.
        /// </summary>
        [JsonProperty("photo_130")]
        public string Photo130 { get; set; }

        /// <summary>
        /// Legacy generic preview URL.
        /// </summary>
        [JsonProperty("src")]
        public string Src { get; set; }

        /// <summary>
        /// URL of the ~604px copy.
        /// </summary>
        [JsonProperty("photo_604")]
        public string Photo604 { get; set; }

        /// <summary>
        /// Alternative large preview URL (legacy alias).
        /// </summary>
        [JsonProperty("src_big")]
        public string SrcBig { get; set; }

        /// <summary>
        /// URL of the ~807px copy.
        /// </summary>
        [JsonProperty("photo_807")]
        public string Photo807 { get; set; }

        /// <summary>
        /// Legacy alias for extended size preview.
        /// </summary>
        [JsonProperty("src_xbig")]
        public string SrcXbig { get; set; }

        /// <summary>
        /// URL of the ~1280px copy.
        /// </summary>
        [JsonProperty("photo_1280")]
        public string Photo1280 { get; set; }

        /// <summary>
        /// Legacy alias for very large preview.
        /// </summary>
        [JsonProperty("src_xxbig")]
        public string SrcXxbig { get; set; }

        /// <summary>
        /// URL of the ~2560px copy.
        /// </summary>
        [JsonProperty("photo_2560")]
        public string Photo2560 { get; set; }

        /// <summary>
        /// Legacy alias for maximum preview size.
        /// </summary>
        [JsonProperty("src_xxxbig")]
        public string SrcXxxbig { get; set; }

        /// <summary>
        /// Direct CDN URL to the photo.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the original (maximum resolution) photo URL.
        /// </summary>
        [JsonProperty("src_original")]
        public string OriginalSource { get; set; }

        /// <summary>
        /// Detailed metadata about the original photo.
        /// </summary>
        [JsonProperty("orig_photo")]
        public OriginalPhoto OriginalPhoto { get; set; }

        /// <summary>
        /// Gets or sets the likes information on the photo.
        /// </summary>
        [JsonProperty("likes")]
        public PhotoLikes Likes { get; set; }

        /// <summary>
        /// Gets or sets the comments information on the photo.
        /// </summary>
        [JsonProperty("comments")]
        public PhotoComments Comments { get; set; }

        /// <summary>
        /// Indicates whether the current user can comment on the photo.
        /// </summary>
        [JsonProperty("can_comment")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanComment { get; set; }

        /// <summary>
        /// Indicates whether the current user can repost the photo.
        /// </summary>
        [JsonProperty("can_repost")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanRepost { get; set; }

        /// <summary>
        /// Indicates if the photo has tags (true = yes, false = no).
        /// </summary>
        [JsonProperty("has_tags")]
        public bool? HasTags { get; set; }

        /// <summary>
        /// The text description of the photo.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// Collection of available photo sizes with URLs and dimensions.
        /// Preferred over legacy size fields.
        /// </summary>
        [JsonProperty("sizes")]
        public List<PhotoSize> Sizes { get; set; }

        /// <summary>
        /// Indicates whether the current user can like the photo.
        /// </summary>
        [JsonProperty("can_like")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanLike { get; set; }

        /// <summary>
        /// Indicates whether the current user can post comments on the photo.
        /// </summary>
        [JsonProperty("can_post")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPost { get; set; }

        /// <summary>
        /// Indicates whether the photo can be published.
        /// </summary>
        [JsonProperty("can_publish")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPublish { get; set; }

        /// <summary>
        /// Indicates whether the current user has liked the photo.
        /// </summary>
        [JsonProperty("user_likes")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? UserLikes { get; set; }

        /// <summary>
        /// Tag collection attached to the photo when returned inside wall/comment attachments.
        /// </summary>
        [JsonProperty("tags")]
        public Collection<PhotoTag> Tags { get; set; }
    }
}
