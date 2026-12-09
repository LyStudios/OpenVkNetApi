using System;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// An exception specific to OpenVK API errors.
    /// Used when processing error responses from the server.
    /// </summary>
    public class OvkApiException : Exception
    {
        /// <summary>
        /// The API error code.
        /// </summary>
        public int ErrorCode { get; }
        /// <summary>The error identifier returned by the OAuth endpoint, if available.</summary>
        public string OAuthError { get; }
        /// <summary>The validation mechanism requested by the server, if supplied.</summary>
        public string ValidationType { get; }
        /// <summary>The validation session identifier returned by the server, if supplied.</summary>
        public string ValidationSid { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="OvkApiException"/> class with an error code and message.
        /// </summary>
        /// <param name="code">The error code from the API response.</param>
        /// <param name="message">The text description of the error.</param>
        public OvkApiException(int code, string message) : this(code, message, null, null, null)
        {
        }

        internal OvkApiException(int code, string message, string oauthError, string validationType, string validationSid)
            : base(message)
        {
            ErrorCode = code;
            OAuthError = oauthError;
            ValidationType = validationType;
            ValidationSid = validationSid;
        }
    }
}
