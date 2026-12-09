using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Ovk
{
    /// <summary>
    /// Represents an external link associated with the OpenVK instance.
    /// </summary>
    public class OvkAboutInstanceLink
    {
        private string _name;
        private string _title;

        /// <summary>
        /// The URL of the link.
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// The display name of the link emitted by OpenVK as <c>name</c>.
        /// </summary>
        [JsonProperty("name")]
        public string Name
        {
            get => _name ?? _title;
            set
            {
                _name = value;
                if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(_title))
                    _title = value;
            }
        }

        /// <summary>
        /// The title or description of the link (synchronized with <see cref="Name"/> for backwards compatibility).
        /// </summary>
        [JsonProperty("title")]
        public string Title
        {
            get => _title ?? _name;
            set
            {
                _title = value;
                if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(_name))
                    _name = value;
            }
        }
    }
}
