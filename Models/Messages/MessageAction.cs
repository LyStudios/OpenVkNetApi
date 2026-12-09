using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents a typed service action object on a chat message.
    /// </summary>
    public class MessageAction
    {
        /// <summary>Action type identifier (for example, <c>"chat_title_update"</c> or <c>"chat_invite_user"</c>).</summary>
        [JsonProperty("type")]
        public string Type { get; set; }

        /// <summary>Identifier of the affected chat member, if applicable.</summary>
        [JsonProperty("member_id")]
        public long? MemberId { get; set; }

        /// <summary>Associated text (such as the new chat title).</summary>
        [JsonProperty("text")]
        public string Text { get; set; }

        /// <summary>Email address associated with the action, if applicable.</summary>
        [JsonProperty("email")]
        public string Email { get; set; }

        /// <summary>Chat photo object (<c>photo_50</c>/<c>photo_100</c>/<c>photo_200</c>) or raw photo string fallback.</summary>
        [JsonProperty("photo")]
        public JToken Photo { get; set; }
    }
}
