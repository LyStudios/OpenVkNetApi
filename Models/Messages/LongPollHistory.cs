using Newtonsoft.Json;
using System.Collections.Generic;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Models.Groups;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents the response from a messages.getLongPollHistory API call.
    /// </summary>
    public class LongPollHistory
    {
        /// <summary>
        /// A list of history events. The exact type of objects is not strictly defined.
        /// </summary>
        [JsonProperty("history")]
        public List<object> History { get; set; }

        /// <summary>
        /// A collection of new messages.
        /// </summary>
        [JsonProperty("messages")]
        public Collection<Message> Messages { get; set; }

        /// <summary>
        /// A list of user profiles related to the history events.
        /// </summary>
        [JsonProperty("profiles")]
        public List<User> Profiles { get; set; }

        /// <summary>
        /// Legacy 32-bit view of the persistent cursor.
        /// </summary>
        /// <exception cref="System.OverflowException">The cursor exceeds the range of an integer.</exception>
        [JsonIgnore]
        public int NewPts
        {
            get => checked((int)PersistentCursor);
            set => PersistentCursor = value;
        }

        /// <summary>The full persistent cursor for the next history request.</summary>
        [JsonProperty("new_pts")]
        public long PersistentCursor { get; set; }

        /// <summary>The latest timestamp for continuing Long Poll.</summary>
        [JsonProperty("new_ts")]
        public long? NewTs { get; set; }

        /// <summary>Community profiles associated with the returned events.</summary>
        [JsonProperty("groups")]
        public List<Group> Groups { get; set; }

        /// <summary>Conversations associated with the returned history events (API >= 5.80).</summary>
        [JsonProperty("conversations")]
        public List<Conversation> Conversations { get; set; }

        /// <summary>Legacy chat objects associated with the returned history events.</summary>
        [JsonProperty("chats")]
        public List<Chat> Chats { get; set; }

        /// <summary>Indicates whether more history events are available for pagination.</summary>
        [JsonProperty("more")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? More { get; set; }
    }
}
