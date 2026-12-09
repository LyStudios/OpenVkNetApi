using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Groups;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents the chat preview details returned by <c>messages.getChatPreview</c>.
    /// </summary>
    public class ChatPreviewDetails
    {
        /// <summary>
        /// Gets or sets the chat preview details.
        /// </summary>
        [JsonProperty("preview")]
        public ChatPreview Preview { get; set; }

        /// <summary>
        /// Gets or sets extended profile information for users (normalized from integer IDs when unhydrated).
        /// </summary>
        [JsonIgnore]
        public List<User> Profiles { get; set; }

        [JsonProperty("profiles")]
        private JToken WireProfiles
        {
            get => Profiles == null ? null : ResponseJson.FromObject(Profiles);
            set => Profiles = value is JArray array
                ? ResponseJson.Convert<List<User>>(ResponseJson.NormalizeEntityIdArray(array))
                : null;
        }

        /// <summary>
        /// Gets or sets extended group information, if requested.
        /// </summary>
        [JsonProperty("groups")]
        public List<Group> Groups { get; set; }

        /// <summary>Gets or sets email entries associated with the preview, if any.</summary>
        [JsonProperty("emails")]
        public List<JToken> Emails { get; set; }

        /// <summary>Gets or sets related conversation objects returned on modern API versions.</summary>
        [JsonProperty("conversations")]
        public List<Conversation> Conversations { get; set; }

        /// <summary>Gets or sets related legacy chat objects.</summary>
        [JsonProperty("chats")]
        public List<Chat> Chats { get; set; }
    }
}
