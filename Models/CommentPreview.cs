using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents a compact comment entry inside <see cref="CommentsInfo.List"/>
    /// returned by <c>newsfeed.getComments</c>.
    /// </summary>
    public class CommentPreview
    {
        /// <summary>
        /// Comment identifier.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Author user identifier.
        /// </summary>
        [JsonProperty("uid")]
        public int Uid { get; set; }

        /// <summary>
        /// Comment text.
        /// </summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>
        /// Comment publication timestamp in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }
    }
}
