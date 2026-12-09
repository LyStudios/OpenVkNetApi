using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents the <c>changed_objects</c> payload returned by <c>messages.getDiff</c>.
    /// </summary>
    public class MessagesDiffChangedObjects
    {
        /// <summary>Changed object entries.</summary>
        [JsonProperty("items")]
        public List<JToken> Items { get; set; }

        /// <summary>Deleted object entries.</summary>
        [JsonProperty("delete_items")]
        public List<JToken> DeleteItems { get; set; }

        /// <summary>Dropped contact identifiers.</summary>
        [JsonProperty("drop_contacts")]
        public List<JToken> DropContacts { get; set; }

        /// <summary>Timestamp of the last contact list update.</summary>
        [JsonProperty("contacts_last_update")]
        public long ContactsLastUpdate { get; set; }
    }
}
