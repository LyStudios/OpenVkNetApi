using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents copyright or source attribution metadata attached to a wall post.
    /// </summary>
    public class PostCopyright
    {
        /// <summary>
        /// Identifier of the copyright entry (typically <c>0</c> on OpenVK).
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Source link URL.
        /// </summary>
        [JsonProperty("link")]
        public string Link { get; set; }

        /// <summary>
        /// Display name of the source.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Copyright type (for example, <c>"link"</c>).
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
