using Newtonsoft.Json;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents effective access control flags for the current user in a group chat.
    /// </summary>
    public class ChatSettingsAcl
    {
        /// <summary>Whether the user can invite new members.</summary>
        [JsonProperty("can_invite")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanInvite { get; set; }

        /// <summary>Whether the user can change chat title and avatar.</summary>
        [JsonProperty("can_change_info")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanChangeInfo { get; set; }

        /// <summary>Whether the user can pin or unpin messages.</summary>
        [JsonProperty("can_change_pin")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanChangePin { get; set; }

        /// <summary>Whether the user can promote or demote chat administrators.</summary>
        [JsonProperty("can_promote_users")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanPromoteUsers { get; set; }

        /// <summary>Whether the user can view the invite link.</summary>
        [JsonProperty("can_see_invite_link")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanSeeInviteLink { get; set; }

        /// <summary>Whether the user can regenerate the invite link.</summary>
        [JsonProperty("can_change_invite_link")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanChangeInviteLink { get; set; }

        /// <summary>Whether the user can moderate messages or members.</summary>
        [JsonProperty("can_moderate")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanModerate { get; set; }

        /// <summary>Whether the user can copy the chat.</summary>
        [JsonProperty("can_copy_chat")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanCopyChat { get; set; }

        /// <summary>Whether the user can start calls in the chat.</summary>
        [JsonProperty("can_call")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanCall { get; set; }

        /// <summary>Whether the user can send mass mentions.</summary>
        [JsonProperty("can_use_mass_mentions")]
        [JsonConverter(typeof(BoolToIntConverter))]
        public bool CanUseMassMentions { get; set; }
    }
}
