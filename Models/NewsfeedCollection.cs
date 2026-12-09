using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents a newsfeed collection, which includes pagination cursors such as <c>next_from</c>, <c>new_from</c>, and <c>new_offset</c>.
    /// </summary>
    /// <typeparam name="T">The type of items in the newsfeed.</typeparam>
    public class NewsfeedCollection<T> : ExtendedCollection<T> where T : class
    {
        /// <summary>
        /// Companion pagination cursor returned by <c>newsfeed.search</c> and <c>newsfeed.getComments</c>.
        /// </summary>
        [JsonProperty("new_from")]
        public string NewFrom { get; set; }

        /// <summary>
        /// Numeric pagination offset returned by <c>newsfeed.search</c> and legacy newsfeed responses.
        /// </summary>
        [JsonProperty("new_offset")]
        public int? NewOffset { get; set; }
    }
}
