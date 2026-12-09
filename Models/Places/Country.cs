using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Places
{
    /// <summary>
    /// Represents a country object in the OpenVK API.
    /// </summary>
    public class Country
    {
        /// <summary>
        /// Gets or sets the country ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the legacy country ID (<c>cid</c>).
        /// </summary>
        [JsonProperty("cid")]
        public int Cid { get; set; }

        /// <summary>
        /// Gets or sets the country title.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the country name.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
