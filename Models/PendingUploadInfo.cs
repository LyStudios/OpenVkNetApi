using Newtonsoft.Json;

namespace OpenVkNetApi.Models
{
    /// <summary>
    /// Describes an uncommitted photo upload returned by OpenVK when upload quota (HTTP 507) is exceeded.
    /// </summary>
    public class PendingUploadInfo
    {
        /// <summary>
        /// Identifier of the pending upload.
        /// </summary>
        [JsonProperty("upload_id")]
        public string UploadId { get; set; }

        /// <summary>
        /// Original uploaded file name.
        /// </summary>
        [JsonProperty("filename")]
        public string Filename { get; set; }

        /// <summary>
        /// Size of the pending upload in bytes.
        /// </summary>
        [JsonProperty("size")]
        public long Size { get; set; }

        /// <summary>
        /// Age of the pending upload in hours.
        /// </summary>
        [JsonProperty("age_hours")]
        public double AgeHours { get; set; }

        /// <summary>
        /// Upload timestamp string.
        /// </summary>
        [JsonProperty("uploaded_at")]
        public string UploadedAt { get; set; }
    }
}
