using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.RequestParameters.Newsfeed
{
    /// <summary>
    /// Parameters for the newsfeed.get method.
    /// </summary>
    public class NewsfeedGetParams
    {
        /// <summary>
        /// A list of additional fields to return for each user.
        /// </summary>
        [ApiParameter("fields")]
        public UserFields Fields { get; set; } = UserFields.None;

        /// <summary>
        /// The value from which to start returning posts for pagination.
        /// </summary>
        [ApiParameter("start_from")]
        public string StartFrom { get; set; } = "0";

        /// <summary>
        /// Unix timestamp to start returning posts from.
        /// </summary>
        [ApiParameter("start_time")]
        public int StartTime { get; set; } = 0;

        /// <summary>
        /// Unix timestamp to end returning posts from.
        /// </summary>
        [ApiParameter("end_time")]
        public int EndTime { get; set; } = 0;

        /// <summary>
        /// Offset for pagination.
        /// </summary>
        [ApiParameter("offset")]
        public int Offset { get; set; } = 0;

        /// <summary>
        /// Number of posts to return.
        /// </summary>
        [ApiParameter("count")]
        public int Count { get; set; } = 30;

        /// <summary>
        /// 1 to return extended information about users and groups.
        /// </summary>
        [ApiParameter("extended")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool Extended { get; set; } = false;

        /// <summary>
        /// A special flag to prevent reporting about online activity.
        /// </summary>
        [ApiParameter("forGodSakePleaseDoNotReportAboutMyOnlineActivity")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool ForGodSakePleaseDoNotReportAboutMyOnlineActivity { get; set; } = false;

        /// <summary>
        /// 1 to return posts from community/user walls that the user is not subscribed to.
        /// </summary>
        [ApiParameter("with_alien_wall_posts")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool WithAlienWallPosts { get; set; } = false;

        /// <summary>
        /// Filters to apply: comma-separated list of items to return (e.g. "post", "photo", "note"). Defaults to "post".
        /// </summary>
        [ApiParameter("filters")]
        public string Filters { get; set; } = "post";

        /// <summary>Identifies a custom feed list.</summary>
        [ApiParameter("list_id")]
        public int? ListId { get; set; }

        /// <summary>Includes posts from banned authors when supported by the instance.</summary>
        [ApiParameter("return_banned")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool? ReturnBanned { get; set; }

        /// <summary>Includes NSFW posts when supported by the instance.</summary>
        [ApiParameter("return_nsfw")]
        [ApiParameterFormat(ParameterFormat.IntegerFromBool)]
        public bool? ReturnNsfw { get; set; }
    }
}
