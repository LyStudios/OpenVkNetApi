using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents a legacy VK / OpenVK chat object.
    /// </summary>
    public class Chat
    {
        /// <summary>
        /// Gets or sets the chat ID.
        /// </summary>
        [JsonProperty("id")]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the type of the dialog (always "chat").
        /// </summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the chat title.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the ID of the chat creator/admin.
        /// </summary>
        [JsonProperty("admin_id")]
        public long AdminId { get; set; }

        /// <summary>
        /// Gets or sets the list of user IDs participating in the chat.
        /// Automatically populated even when <c>fields</c> causes the server to return profile objects.
        /// </summary>
        [JsonIgnore]
        public List<long> Users { get; set; }

        /// <summary>
        /// Gets or sets the expanded user profiles participating in the chat when <c>fields</c> were requested.
        /// </summary>
        [JsonIgnore]
        public List<User> UserProfiles { get; set; }

        [JsonProperty("users")]
        private JToken WireUsers
        {
            get => UserProfiles != null ? ResponseJson.FromObject(UserProfiles) :
                Users == null ? null : ResponseJson.FromObject(Users);
            set
            {
                if (!(value is JArray items))
                {
                    Users = null;
                    UserProfiles = null;
                    return;
                }

                var ids = new List<long>(items.Count);
                List<User> profiles = null;

                foreach (var item in items)
                {
                    if (item is JObject profileObj)
                    {
                        if (profiles == null)
                            profiles = new List<User>(items.Count);

                        var profile = ResponseJson.Convert<User>(profileObj);
                        if (profile != null)
                        {
                            profiles.Add(profile);
                            if (profile.Id != 0)
                                ids.Add(profile.Id);
                        }
                    }
                    else
                    {
                        var id = ResponseJson.TryGetLong(item);
                        if (id.HasValue)
                            ids.Add(id.Value);
                    }
                }

                Users = ids;
                UserProfiles = profiles;
            }
        }

        /// <summary>
        /// Gets or sets the number of members in the chat.
        /// </summary>
        [JsonProperty("members_count")]
        public int MembersCount { get; set; }

        /// <summary>
        /// Gets or sets push notification settings for the chat.
        /// </summary>
        [JsonProperty("push_settings")]
        public ConversationPushSettings PushSettings { get; set; }

        /// <summary>
        /// Gets or sets the 50px photo URL.
        /// </summary>
        [JsonProperty("photo_50")]
        public string Photo50 { get; set; }

        /// <summary>
        /// Gets or sets the 100px photo URL.
        /// </summary>
        [JsonProperty("photo_100")]
        public string Photo100 { get; set; }

        /// <summary>
        /// Gets or sets the 200px photo URL.
        /// </summary>
        [JsonProperty("photo_200")]
        public string Photo200 { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user left the chat.
        /// </summary>
        [JsonProperty("left")]
        public int Left { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user was kicked from the chat.
        /// </summary>
        [JsonProperty("kicked")]
        public int Kicked { get; set; }

        /// <summary>Gets or sets the owner ID of the chat.</summary>
        [JsonProperty("owner_id")]
        public long? OwnerId { get; set; }

        /// <summary>Gets or sets administrator IDs of the chat.</summary>
        [JsonProperty("admin_ids")]
        public List<long> AdminIds { get; set; }

        /// <summary>Gets or sets the chat description.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>Gets or sets the local chat identifier.</summary>
        [JsonProperty("local_id")]
        public long? LocalId { get; set; }

        /// <summary>Gets or sets the legacy chat identifier (<c>chat_id</c>).</summary>
        [JsonProperty("chat_id")]
        public long? ChatId { get; set; }

        /// <summary>Gets or sets the full-resolution chat avatar URL.</summary>
        [JsonProperty("avatar_max")]
        public string AvatarMax { get; set; }

        /// <summary>Gets or sets the identifier of the current chat photo.</summary>
        [JsonProperty("photo_id")]
        public long? PhotoId { get; set; }

        /// <summary>Gets or sets member IDs when emitted under <c>members</c>.</summary>
        [JsonProperty("members")]
        public List<long> Members { get; set; }

        /// <summary>Gets or sets effective access control flags for the current user.</summary>
        [JsonProperty("acl")]
        public ChatSettingsAcl Acl { get; set; }

        /// <summary>Gets or sets role-based chat permission settings.</summary>
        [JsonProperty("permissions")]
        public ChatSettingsPermissions Permissions { get; set; }
    }
}
