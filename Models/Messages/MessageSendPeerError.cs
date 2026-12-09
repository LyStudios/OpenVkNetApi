using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>Error returned for a recipient of messages.send.</summary>
    public class MessageSendPeerError
    {
        /// <summary>Error code.</summary>
        [JsonProperty("code")]
        public int Code { get; set; }

        [JsonProperty("error_code")]
        private int WireErrorCode
        {
            set
            {
                if (Code == 0)
                    Code = value;
            }
        }

        /// <summary>Server-provided error description.</summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("error_msg")]
        private string WireErrorMsg
        {
            set
            {
                if (string.IsNullOrEmpty(Description))
                    Description = value;
            }
        }

        /// <summary>Optional request parameters attached by OpenVK-IM error envelopes.</summary>
        [JsonProperty("request_params")]
        public List<RequestParam> RequestParams { get; set; }
    }
}
