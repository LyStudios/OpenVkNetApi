using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Batch
{
    internal sealed class BatchResult
    {
        [JsonProperty("responses")]
        public List<BatchResponse> Responses { get; set; }
    }
}
