using Newtonsoft.Json;

namespace OpenVkNetApi.Models.Video
{
    /// <summary>
    /// Represents the files structure containing links to video streams of different qualities.
    /// </summary>
    [JsonConverter(typeof(VideoFilesConverter))]
    public class VideoFiles
    {
        /// <summary>Gets or sets the URL of an external embedded video stream (for example YouTube).</summary>
        [JsonProperty("external")]
        public string External { get; set; }

        /// <summary>Gets or sets the URL of the 240p MP4 video stream.</summary>
        [JsonProperty("mp4_240")]
        public string Mp4240 { get; set; }

        /// <summary>Gets or sets the URL of the 360p MP4 video stream.</summary>
        [JsonProperty("mp4_360")]
        public string Mp4360 { get; set; }

        /// <summary>
        /// Gets or sets the URL of the 480p MP4 video stream.
        /// </summary>
        [JsonProperty("mp4_480")]
        public string Mp4480 { get; set; }

        /// <summary>Gets or sets the URL of the 720p MP4 video stream.</summary>
        [JsonProperty("mp4_720")]
        public string Mp4720 { get; set; }

        /// <summary>Gets or sets the URL of the 1080p MP4 video stream.</summary>
        [JsonProperty("mp4_1080")]
        public string Mp41080 { get; set; }

        /// <summary>Gets or sets the URL of the HLS video stream.</summary>
        [JsonProperty("hls")]
        public string Hls { get; set; }
    }
}
