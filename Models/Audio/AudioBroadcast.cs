using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Audio
{
    /// <summary>
    /// Represents an audio broadcast object.
    /// </summary>
    public class AudioBroadcast
    {
        /// <summary>
        /// The ID of the broadcasting user or community.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// First name when the broadcaster is a user.
        /// </summary>
        [JsonProperty("first_name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Last name when the broadcaster is a user.
        /// </summary>
        [JsonProperty("last_name")]
        public string LastName { get; set; }

        /// <summary>
        /// The name of the broadcasting user or community.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// The screen name of the broadcasting user or community.
        /// </summary>
        [JsonProperty("screen_name")]
        public string ScreenName { get; set; }

        /// <summary>
        /// Indicates if the community is closed.
        /// </summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool IsClosed { get; set; }

        /// <summary>
        /// The type of the broadcasting entity (e.g., "user", "group").
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Indicates if the current user is a member of the broadcasting community.
        /// </summary>
        [JsonProperty("is_member")]
        public int IsMember { get; set; }

        /// <summary>
        /// Indicates if the current user is an administrator of the broadcasting community.
        /// </summary>
        [JsonProperty("is_admin")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsAdmin { get; set; }

        /// <summary>
        /// Indicates if the broadcasting user or community is deactivated.
        /// </summary>
        [JsonProperty("deactivated")]
        public bool? Deactivated { get; set; }

        /// <summary>
        /// Indicates if the current user can access the closed community.
        /// </summary>
        [JsonProperty("can_access_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanAccessClosed { get; set; }

        /// <summary>
        /// Indicates whether the current user is blocked by the community.
        /// </summary>
        [JsonProperty("is_me_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMeBlocked { get; set; }

        /// <summary>
        /// Indicates whether messages from the community are blocked.
        /// </summary>
        [JsonProperty("is_messages_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMessagesBlocked { get; set; }

        /// <summary>
        /// Indicates whether the current user can message the community.
        /// </summary>
        [JsonProperty("can_message")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanMessage { get; set; }

        /// <summary>
        /// The audio file currently being broadcast.
        /// </summary>
        [JsonProperty("status_audio")]
        public Audio StatusAudio { get; set; }
    }
}
