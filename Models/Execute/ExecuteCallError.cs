using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Execute
{
    /// <summary>An error reported by an API call within VKScript.</summary>
    public class ExecuteCallError : ApiError
    {
        /// <summary>Name of the API method that failed inside VKScript.</summary>
        [JsonProperty("method")]
        public string Method { get; set; }
    }
}
