using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Messages
{
    /// <summary>
    /// Represents the sort identifier used in conversations for ordering messages.
    /// </summary>
    public class SortId
    {
        /// <summary>
        /// Legacy 32-bit view of <see cref="MajorId64"/>.
        /// </summary>
        [JsonIgnore]
        public int MajorId
        {
            get => checked((int)MajorId64);
            set => MajorId64 = value;
        }

        /// <summary>
        /// Legacy 32-bit view of <see cref="MinorId64"/>.
        /// </summary>
        [JsonIgnore]
        public int MinorId
        {
            get => checked((int)MinorId64);
            set => MinorId64 = value;
        }

        /// <summary>
        /// Full 64-bit major sort ID emitted by OpenVK / OpenVK-IM.
        /// </summary>
        [JsonProperty("major_id")]
        public long MajorId64 { get; set; }

        /// <summary>
        /// Full 64-bit minor sort ID emitted by OpenVK / OpenVK-IM.
        /// </summary>
        [JsonProperty("minor_id")]
        public long MinorId64 { get; set; }
    }
}
