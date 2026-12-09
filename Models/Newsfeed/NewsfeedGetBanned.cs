using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models.Users;
using OpenVkNetApi.Models.Groups;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Models.Newsfeed
{
    /// <summary>
    /// Represents the response from a newsfeed.getBanned API call.
    /// </summary>
    public class NewsfeedGetBanned
    {
        /// <summary>
        /// The total number of banned items.
        /// </summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>
        /// A list of banned users and/or communities.
        /// </summary>
        [JsonProperty("items")]
        public List<object> Items { get; set; }

        /// <summary>
        /// A list of banned groups. When <c>extended</c> is false, contains stub groups populated with IDs.
        /// </summary>
        [JsonIgnore]
        public List<Group> Groups { get; set; }

        /// <summary>
        /// A list of banned group IDs (negative or positive, matching the wire values when unextended).
        /// </summary>
        [JsonIgnore]
        public List<int> GroupIds { get; set; }

        [JsonProperty("groups")]
        private JToken WireGroups
        {
            get => Groups != null ? ResponseJson.FromObject(Groups) :
                GroupIds == null ? null : ResponseJson.FromObject(GroupIds);
            set
            {
                if (!(value is JArray entries))
                {
                    Groups = null;
                    GroupIds = null;
                    return;
                }

                var groups = new List<Group>(entries.Count);
                var groupIds = new List<int>(entries.Count);

                foreach (var entry in entries)
                {
                    if (entry is JObject obj)
                    {
                        var group = ResponseJson.Convert<Group>(obj);
                        if (group != null)
                        {
                            groups.Add(group);
                            groupIds.Add(group.RealId ?? group.Id);
                        }
                    }
                    else
                    {
                        var rawId = ResponseJson.TryGetInt(entry);
                        if (rawId.HasValue)
                        {
                            groupIds.Add(rawId.Value);
                            groups.Add(new Group
                            {
                                Id = rawId.Value < 0 && rawId.Value > int.MinValue ? Math.Abs(rawId.Value) : rawId.Value,
                                RealId = rawId.Value
                            });
                        }
                    }
                }

                Groups = groups;
                GroupIds = groupIds;
            }
        }

        /// <summary>
        /// A list of banned user IDs.
        /// </summary>
        [JsonProperty("members")]
        public List<int> Members { get; set; }

        /// <summary>
        /// A list of user profiles related to the banned items.
        /// </summary>
        [JsonProperty("profiles")]
        public List<User> Profiles { get; set; }
    }
}
