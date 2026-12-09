using System.Collections.Generic;
using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Board
{
    /// <summary>
    /// Represents a collection of board topics.
    /// </summary>
    public class BoardTopics : ExtendedCollection<BoardTopic>
    {
        /// <summary>
        /// Indicates if the current user can add new topics.
        /// </summary>
        [JsonProperty("can_add_topics")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanAddTopics { get; set; }

        /// <summary>Default topic sort order returned by OpenVK.</summary>
        [JsonProperty("default_order")]
        public int? DefaultOrder { get; set; }

        /// <summary>Legacy alias of <c>items</c> emitted by <c>board.getTopics</c>.</summary>
        [JsonProperty("topics")]
        public List<BoardTopic> Topics { get; set; }
    }
}
