using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Groups
{
    /// <summary>
    /// Represents section counters returned for a community when <c>fields=counters</c> is requested.
    /// </summary>
    public class GroupCounters
    {
        /// <summary>Number of discussion board topics.</summary>
        [JsonProperty("topics")]
        public int? Topics { get; set; }

        /// <summary>Number of photos in the community.</summary>
        [JsonProperty("photos")]
        public int? Photos { get; set; }

        /// <summary>Number of videos in the community.</summary>
        [JsonProperty("videos")]
        public int? Videos { get; set; }

        /// <summary>Number of photo albums in the community.</summary>
        [JsonProperty("albums")]
        public int? Albums { get; set; }

        /// <summary>Number of documents in the community.</summary>
        [JsonProperty("docs")]
        public int? Docs { get; set; }
    }
}
