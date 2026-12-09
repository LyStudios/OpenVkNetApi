using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents settings of a group chat conversation.
    /// </summary>
    public class ChatSettings
    {
        /// <summary>
        /// Gets or sets the number of members in the conversation.
        /// </summary>
        [JsonProperty("members_count")]
        public int MembersCount { get; set; }

        /// <summary>
        /// Gets or sets the title of the conversation.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the pinned message in the conversation, if any.
        /// </summary>
        [JsonProperty("pinned_message")]
        public Message PinnedMessage { get; set; }

        /// <summary>
        /// Gets or sets the state of the current user in the chat (in, left, kicked).
        /// </summary>
        [JsonProperty("state")]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the chat photo URLs (e.g. photo_50, photo_100, photo_200).
        /// </summary>
        [JsonProperty("photo")]
        public Dictionary<string, string> Photo { get; set; }

        /// <summary>
        /// Gets or sets the IDs of currently active members in the chat.
        /// </summary>
        [JsonProperty("active_ids")]
        public List<long> ActiveIds { get; set; }

        /// <summary>
        /// Gets or sets the admin/owner ID of the chat.
        /// </summary>
        [JsonProperty("admin_id")]
        public long? AdminId { get; set; }

        /// <summary>Gets or sets the chat owner ID.</summary>
        [JsonProperty("owner_id")]
        public long? OwnerId { get; set; }

        /// <summary>Gets or sets the list of administrator IDs in the chat.</summary>
        [JsonProperty("admin_ids")]
        public List<long> AdminIds { get; set; }

        /// <summary>Gets or sets member IDs in the chat.</summary>
        [JsonProperty("members")]
        public List<long> Members { get; set; }

        /// <summary>Gets or sets user IDs in the chat.</summary>
        [JsonProperty("users")]
        public List<long> Users { get; set; }

        /// <summary>Gets or sets effective access control flags for the current user.</summary>
        [JsonProperty("acl")]
        public ChatSettingsAcl Acl { get; set; }

        /// <summary>Gets or sets role-based chat permission settings.</summary>
        [JsonProperty("permissions")]
        public ChatSettingsPermissions Permissions { get; set; }

        /// <summary>Gets or sets whether this chat is a community channel.</summary>
        [JsonProperty("is_group_channel")]
        public bool IsGroupChannel { get; set; }

        /// <summary>Gets or sets whether this chat is a service conversation.</summary>
        [JsonProperty("is_service")]
        public bool IsService { get; set; }

        /// <summary>Gets or sets whether this chat uses disappearing messages.</summary>
        [JsonProperty("is_disappearing")]
        public bool IsDisappearing { get; set; }

        /// <summary>Gets or sets the 50px chat avatar URL.</summary>
        [JsonProperty("photo_50")]
        public string Photo50 { get; set; }

        /// <summary>Gets or sets the 100px chat avatar URL.</summary>
        [JsonProperty("photo_100")]
        public string Photo100 { get; set; }

        /// <summary>Gets or sets the 200px chat avatar URL.</summary>
        [JsonProperty("photo_200")]
        public string Photo200 { get; set; }

        /// <summary>Gets or sets the full-resolution chat avatar URL.</summary>
        [JsonProperty("avatar_max")]
        public string AvatarMax { get; set; }
    }
}
