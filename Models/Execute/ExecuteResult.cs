using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OpenVkNetApi.Models.Execute
{
    /// <summary>The VKScript result and any errors reported by its API calls.</summary>
    public class ExecuteResult
    {
        /// <summary>The value returned by the script.</summary>
        [JsonProperty("response")]
        public JToken Response { get; set; }

        /// <summary>Errors reported by API calls inside the script.</summary>
        [JsonProperty("execute_errors")]
        public List<ExecuteCallError> Errors { get; set; } = new List<ExecuteCallError>();

        /// <summary>Optional hoisted <c>fo</c> payload emitted by OpenVK's <c>execute</c> handler when present.</summary>
        [JsonProperty("fo")]
        public JToken Fo { get; set; }
    }
}
