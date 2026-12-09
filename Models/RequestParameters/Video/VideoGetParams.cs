using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.RequestParameters.Video
{
    /// <summary>
    /// Parameters for the video.get method.
    /// </summary>
    public class VideoGetParams
    {
        /// <summary>
        /// ID of the user or community that owns the video.
        /// </summary>
        [ApiParameter("owner_id")]
        public int OwnerId { get; set; } = 0;

        /// <summary>
        /// A comma-separated list of video IDs in the format 'owner_id_video_id'.
        /// </summary>
        [ApiParameter("videos")]
        public string Videos { get; set; } = "";

        /// <summary>
        /// A list of additional fields to return for each user.
        /// </summary>
        [ApiParameter("fields")]
        public UserFields Fields { get; set; } = UserFields.None;

        /// <summary>
        /// Offset for pagination.
        /// </summary>
        [ApiParameter("offset")]
        public int Offset { get; set; } = 0;

        /// <summary>
        /// Number of videos to return.
        /// </summary>
        [ApiParameter("count")]
        public int Count { get; set; } = 30;

        /// <summary>
        /// 1 to return extended information about users and groups.
        /// </summary>
        [ApiParameter("extended")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool Extended { get; set; } = false;

        /// <summary>Video ID in the legacy form of the request.</summary>
        [ApiParameter("video_id")]
        public long? VideoId { get; set; }

        /// <summary>Group ID in the legacy form of the request.</summary>
        [ApiParameter("gid")]
        public long? Gid { get; set; }
    }
}
