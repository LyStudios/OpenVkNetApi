using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Lists conversation message IDs of newly arrived messages inside <see cref="ConversationDiff"/>.
    /// </summary>
    public class ConversationDiffNewMessages
    {
        /// <summary>Conversation message IDs.</summary>
        [JsonProperty("cmids")]
        public List<long> Cmids { get; set; }
    }
}
