using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Users
{
    /// <summary>
    /// Represents a country object attached to a user profile.
    /// </summary>
    public class Country
    {
        /// <summary>
        /// The country ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// The country title.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }
    }
}
