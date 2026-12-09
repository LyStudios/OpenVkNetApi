using System.Collections.Generic;
using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents the result of an account validation request.
    /// </summary>
    public class AccountValidationResult
    {
        /// <summary>
        /// The validation flow name (e.g., "need_password").
        /// </summary>
        [JsonProperty("flow_name")]
        public string FlowName { get; set; }

        /// <summary>
        /// List of supported authentication flow names (for example, <c>["password"]</c>).
        /// </summary>
        [JsonProperty("flow_names")]
        public List<string> FlowNames { get; set; }

        /// <summary>
        /// Next authentication step returned when the account exists.
        /// </summary>
        [JsonProperty("next_step")]
        public AccountValidationNextStep NextStep { get; set; }

        /// <summary>
        /// The session ID for validation.
        /// </summary>
        [JsonProperty("sid")]
        public string Sid { get; set; }

        /// <summary>
        /// Indicates whether the supplied login was recognized as an email address.
        /// </summary>
        [JsonProperty("is_email")]
        public bool? IsEmail { get; set; }

        /// <summary>
        /// Indicates whether the supplied login was recognized as a phone number.
        /// </summary>
        [JsonProperty("is_phone")]
        public bool? IsPhone { get; set; }

        /// <summary>
        /// Echoed login string validated by the server.
        /// </summary>
        [JsonProperty("login")]
        public string Login { get; set; }
    }
}
