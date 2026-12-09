using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Photos
{
    /// <summary>
    /// Represents likes information for a photo.
    /// </summary>
    public class PhotoLikes
    {
        private int? _count;
        private int? _likes;

        /// <summary>
        /// The number of likes (serialized by OpenVK as <c>count</c>).
        /// </summary>
        [JsonProperty("count")]
        public int? Count
        {
            get => _count ?? _likes;
            set
            {
                _count = value;
                if (value.HasValue)
                    _likes = value;
            }
        }

        /// <summary>
        /// Legacy alias for <see cref="Count"/>. Synchronized with <c>count</c> when deserialized from OpenVK.
        /// </summary>
        [JsonProperty("likes")]
        public int? Likes
        {
            get => _likes ?? _count;
            set
            {
                _likes = value;
                if (value.HasValue && !_count.HasValue)
                    _count = value;
            }
        }

        /// <summary>
        /// Indicates if the current user has liked the photo.
        /// </summary>
        [JsonProperty("user_likes")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? UserLikes { get; set; }

        /// <summary>
        /// Indicates if the current user can like the photo.
        /// </summary>
        [JsonProperty("can_like")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanLike { get; set; }

        /// <summary>
        /// Indicates if the current user can publish the like.
        /// </summary>
        [JsonProperty("can_publish")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPublish { get; set; }
    }
}
