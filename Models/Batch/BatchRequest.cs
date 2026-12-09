using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Batch
{
    /// <summary>A single API call in a batch.</summary>
    public class BatchRequest
    {
        /// <summary>Caller-provided identifier echoed in the response.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>OpenVK method name, including its section.</summary>
        [JsonProperty("method")]
        public string Method { get; set; }

        /// <summary>Parameters indexed by their OpenVK wire names.</summary>
        [JsonProperty("params")]
        public Dictionary<string, string> Parameters { get; set; }
    }
}
