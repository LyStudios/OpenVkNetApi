using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Represents an error returned by the OpenVK API.
    /// Used for deserializing standard API error responses.
    /// </summary>
    public class ApiError
    {
        /// <summary>
        /// The API error code.
        /// </summary>
        [JsonProperty("error_code")]
        public int ErrorCode { get; set; }

        /// <summary>
        /// A description of the error.
        /// </summary>
        [JsonProperty("error_msg")]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// The OAuth / authorization error code string (e.g., "need_validation", "invalid_grant").
        /// </summary>
        [JsonProperty("error")]
        public string Error { get; set; }

        /// <summary>
        /// The OAuth / authorization error description.
        /// </summary>
        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        /// <summary>The validation mechanism requested by the authorization server.</summary>
        [JsonProperty("validation_type")]
        public string ValidationType { get; set; }

        /// <summary>The validation session identifier returned by the authorization server.</summary>
        [JsonProperty("validation_sid")]
        public string ValidationSid { get; set; }

        /// <summary>Masked phone number returned in two-factor validation challenges.</summary>
        [JsonProperty("phone_mask")]
        public string PhoneMask { get; set; }

        /// <summary>Redirect URI returned in two-factor validation challenges.</summary>
        [JsonProperty("redirect_uri")]
        public string RedirectUri { get; set; }

        /// <summary>Resend channel indicator returned in two-factor validation challenges.</summary>
        [JsonProperty("validation_resend")]
        public string ValidationResend { get; set; }

        /// <summary>List of pending uncommitted uploads returned when upload quota (HTTP 507) is exceeded.</summary>
        [JsonProperty("pending_uploads")]
        public System.Collections.Generic.List<PendingUploadInfo> PendingUploads { get; set; }

        /// <summary>
        /// The request parameters that caused the error.
        /// </summary>
        [JsonProperty("request_params")]
        public System.Collections.Generic.List<RequestParam> RequestParams { get; set; }

        /// <summary>
        /// Returns a string representation of the API error.
        /// </summary>
        /// <returns>A string in the format "Code: Message".</returns>
        public override string ToString()
        {
            var msg = !string.IsNullOrEmpty(ErrorMessage) ? ErrorMessage : (!string.IsNullOrEmpty(ErrorDescription) ? ErrorDescription : Error);
            return $"{ErrorCode}: {msg}";
        }
    }
}
