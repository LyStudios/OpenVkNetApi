using Newtonsoft.Json;
using System.Collections.Generic;

namespace OpenVkNetApi.Models.Docs
{
    /// <summary>
    /// Represents a document.
    /// </summary>
    public class Doc
    {
        /// <summary>
        /// The document ID.
        /// </summary>
        [JsonProperty("id")]
        public int Id { get; set; }

        /// <summary>
        /// Legacy alias of <see cref="Id"/> emitted by OpenVK.
        /// </summary>
        [JsonProperty("did")]
        public int? Did { get; set; }

        /// <summary>
        /// The document owner's ID (may hold a virtual ID on OpenVK; see <see cref="TrueOwnerId"/>).
        /// </summary>
        [JsonProperty("owner_id")]
        public int OwnerId { get; set; }

        /// <summary>
        /// Real owner ID of the document in OpenVK (or <c>0</c> if hidden).
        /// </summary>
        [JsonProperty("true_owner_id")]
        public int? TrueOwnerId { get; set; }

        /// <summary>
        /// The document title.
        /// </summary>
        [JsonProperty("title")]
        public string Title { get; set; }

        /// <summary>
        /// The file size in bytes.
        /// </summary>
        [JsonProperty("size")]
        public long Size { get; set; }

        /// <summary>
        /// The file extension.
        /// </summary>
        [JsonProperty("ext")]
        public string Extension { get; set; }

        /// <summary>
        /// The URL of the document.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// The date when the document was uploaded, in Unix time.
        /// </summary>
        [JsonProperty("date")]
        public long Date { get; set; }

        /// <summary>
        /// The document type.
        /// </summary>
        [JsonProperty("type")]
        public int Type { get; set; }

        /// <summary>
        /// Indicates if the document is hidden.
        /// </summary>
        [JsonProperty("is_hidden")]
        public int IsHidden { get; set; }

        /// <summary>
        /// Indicates if the document is licensed.
        /// </summary>
        [JsonProperty("is_licensed")]
        public int IsLicensed { get; set; }

        /// <summary>
        /// Indicates if the document is marked as unsafe.
        /// </summary>
        [JsonProperty("is_unsafe")]
        public int IsUnsafe { get; set; }

        /// <summary>
        /// The folder ID.
        /// </summary>
        [JsonProperty("folder_id")]
        public int FolderId { get; set; }

        /// <summary>
        /// The access key for the document.
        /// </summary>
        [JsonProperty("access_key")]
        public string AccessKey { get; set; }

        /// <summary>
        /// The preview data for the document.
        /// </summary>
        [JsonProperty("preview")]
        public DocPreview Preview { get; set; }

        /// <summary>
        /// A list of tags for the document.
        /// </summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; set; }

        /// <summary>
        /// Indicates if the current user can manage/delete the document.
        /// </summary>
        [JsonProperty("can_manage")]
        public bool? CanManage { get; set; }

        /// <summary>
        /// Private direct URL for document access in OpenVK.
        /// </summary>
        [JsonProperty("private_url")]
        public string PrivateUrl { get; set; }
    }
}
