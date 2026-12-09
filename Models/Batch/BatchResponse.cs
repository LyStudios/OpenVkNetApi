using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Batch
{
    /// <summary>The result or API error of a single call in a batch.</summary>
    public class BatchResponse
    {
        /// <summary>The corresponding request identifier.</summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>The successful call envelope as returned by the server.</summary>
        [JsonProperty("body")]
        public JObject Body { get; set; }

        /// <summary>The successful call's response payload, when present.</summary>
        [JsonIgnore]
        public JToken Response => Body?["response"];

        /// <summary>The API error for this call, when one occurred.</summary>
        [JsonProperty("error")]
        public ApiError Error { get; set; }
    }
}
