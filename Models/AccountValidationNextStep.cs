using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents the next authentication step returned by <c>auth.validateAccount</c>.
    /// </summary>
    public class AccountValidationNextStep
    {
        /// <summary>
        /// Verification method expected on the next step (for example, <c>"password"</c>).
        /// </summary>
        [JsonProperty("verification_method")]
        public string VerificationMethod { get; set; }
    }
}
