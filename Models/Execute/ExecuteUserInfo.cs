using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Account;
using OpenVkNetApi.Models.Users;

namespace OpenVkNetApi.Models.Execute
{
    /// <summary>
    /// Represents the aggregated response from the execute.getUserInfo method.
    /// </summary>
    public class ExecuteUserInfo
    {
        /// <summary>
        /// Gets or sets the full user profile.
        /// </summary>
        [JsonProperty("profile")]
        public User Profile { get; set; }

        /// <summary>
        /// Gets or sets general account info and settings.
        /// </summary>
        [JsonProperty("info")]
        public AccountInfo Info { get; set; }

        /// <summary>
        /// Gets or sets user counters (friends, messages, notifications, etc.).
        /// </summary>
        [JsonProperty("counters")]
        public AccountCounters Counters { get; set; }

        /// <summary>
        /// Gets or sets newsfeed initial data.
        /// </summary>
        [JsonProperty("newsfeed")]
        public ExecuteNewsfeedData Newsfeed { get; set; }

        /// <summary>
        /// Gets or sets current server timestamp in Unix time.
        /// </summary>
        [JsonProperty("time")]
        public long Time { get; set; }

        /// <summary>
        /// Indicates if buying votes is allowed.
        /// </summary>
        [JsonProperty("allow_buy_votes")]
        public int AllowBuyVotes { get; set; }

        /// <summary>
        /// Indicates if HTML games are shown.
        /// </summary>
        [JsonProperty("show_html_games")]
        public int ShowHtmlGames { get; set; }

        /// <summary>
        /// Gets or sets default audio player identifier string.
        /// </summary>
        [JsonProperty("defaultAudioPlayer")]
        public string DefaultAudioPlayer { get; set; }

        /// <summary>Ad stoplist entries (<c>ads_stoplist</c>).</summary>
        [JsonProperty("ads_stoplist")]
        public List<JToken> AdsStoplist { get; set; }

        /// <summary>Ad stoplist entries (<c>ads_stop_list</c>, mobile procedure variant).</summary>
        [JsonProperty("ads_stop_list")]
        public List<JToken> AdsStopList { get; set; }

        /// <summary>Indicates whether there are new feed items (<c>has_new_items</c>).</summary>
        [JsonProperty("has_new_items")]
        public int? HasNewItems { get; set; }

        /// <summary>Whether Vigo telemetry is enabled (<c>use_vigo</c>).</summary>
        [JsonProperty("use_vigo")]
        public bool? UseVigo { get; set; }

        /// <summary>Vigo connect timeout in milliseconds.</summary>
        [JsonProperty("vigo_connect_timeout")]
        public int? VigoConnectTimeout { get; set; }

        /// <summary>Vigo read timeout in milliseconds.</summary>
        [JsonProperty("vigo_read_timeout")]
        public int? VigoReadTimeout { get; set; }
    }
}
