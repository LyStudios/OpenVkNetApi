using Newtonsoft.Json;
using System.Collections.Generic;

namespace OpenVkNetApi.Models.Wall
{
    /// <summary>
    /// Represents the result of a wall.createComment API call.
    /// </summary>
    public class WallCreateComment
    {
        /// <summary>
        /// The ID of the created comment.
        /// </summary>
        [JsonProperty("comment_id")]
        public int CommentId { get; set; }

        [JsonProperty("cid")]
        private int Cid { set { if (CommentId == 0) CommentId = value; } }

        /// <summary>
        /// A stack of parent comment IDs for replies. Currently always empty in PHP.
        /// </summary>
        [JsonProperty("parents_stack")]
        public List<int> ParentsStack { get; set; }
    }
}
