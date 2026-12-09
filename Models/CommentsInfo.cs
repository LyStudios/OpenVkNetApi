using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents comments metadata on a resource.
    /// </summary>
    [JsonConverter(typeof(CommentsInfoConverter))]
    public class CommentsInfo
    {
        /// <summary>
        /// The total number of comments.
        /// </summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>
        /// Indicates if the current user can post comments.
        /// </summary>
        [JsonProperty("can_post")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanPost { get; set; }

        /// <summary>
        /// Preview list of comments returned by <c>newsfeed.getComments</c>.
        /// </summary>
        [JsonProperty("list")]
        public List<CommentPreview> List { get; set; }
    }
}
