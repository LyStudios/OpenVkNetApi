using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Audio
{
    /// <summary>
    /// Represents a community/group broadcasting audio.
    /// </summary>
    public sealed class BroadcastGroup : BroadcastItem
    {
        /// <summary>
        /// Gets or sets the name of the group.
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; } = "";

        /// <summary>
        /// Gets or sets the screen name (short address) of the group.
        /// </summary>
        [JsonProperty("screen_name")]
        public string ScreenName { get; set; } = "";

        /// <summary>
        /// Gets or sets a value indicating whether the group is closed (private).
        /// </summary>
        [JsonProperty("is_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool IsClosed { get; set; }

        /// <summary>
        /// Gets or sets the type of the community (e.g., "group", "page", "event").
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; } = "";

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a member of the community.
        /// </summary>
        [JsonProperty("is_member")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMember { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is an administrator of the community.
        /// </summary>
        [JsonProperty("is_admin")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsAdmin { get; set; }

        /// <summary>
        /// Gets or sets the deactivation status of the community, if any.
        /// </summary>
        [JsonProperty("deactivated")]
        [JsonConverter(typeof(DeactivatedConverter))]
        public string Deactivated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can access the closed group.
        /// </summary>
        [JsonProperty("can_access_closed")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanAccessClosed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is blocked by the community.
        /// </summary>
        [JsonProperty("is_me_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMeBlocked { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether community messages are blocked.
        /// </summary>
        [JsonProperty("is_messages_blocked")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? IsMessagesBlocked { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can message the community.
        /// </summary>
        [JsonProperty("can_message")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool? CanMessage { get; set; }
    }
}
