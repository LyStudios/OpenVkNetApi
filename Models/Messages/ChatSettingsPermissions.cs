using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents configured role-based permissions for a group chat
    /// (values are typically <c>"all"</c>, <c>"admin"</c>, or <c>"owner"</c>).
    /// </summary>
    public class ChatSettingsPermissions
    {
        /// <summary>Who can invite new members.</summary>
        [JsonProperty("invite")]
        public string Invite { get; set; }

        /// <summary>Who can change chat title and photo.</summary>
        [JsonProperty("change_info")]
        public string ChangeInfo { get; set; }

        /// <summary>Who can pin or unpin messages.</summary>
        [JsonProperty("change_pin")]
        public string ChangePin { get; set; }

        /// <summary>Who can send mass mentions.</summary>
        [JsonProperty("use_mass_mentions")]
        public string UseMassMentions { get; set; }

        /// <summary>Who can view the chat invite link.</summary>
        [JsonProperty("see_invite_link")]
        public string SeeInviteLink { get; set; }

        /// <summary>Who can reset the chat invite link.</summary>
        [JsonProperty("change_invite_link")]
        public string ChangeInviteLink { get; set; }

        /// <summary>Who can initiate group calls.</summary>
        [JsonProperty("call")]
        public string Call { get; set; }

        /// <summary>Who can assign or revoke chat administrators.</summary>
        [JsonProperty("change_admins")]
        public string ChangeAdmins { get; set; }
    }
}
