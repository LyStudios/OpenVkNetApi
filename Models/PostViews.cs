using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents view count metadata for a wall post.
    /// </summary>
    public class PostViews
    {
        /// <summary>
        /// Number of recorded views for the post.
        /// </summary>
        [JsonProperty("count")]
        public int Count { get; set; }
    }
}
