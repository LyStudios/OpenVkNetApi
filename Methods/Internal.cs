using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Utils;

namespace OpenVkNetApi.Methods
{
    /// <summary>Wraps the OpenVK internal notification route.</summary>
    public class Internal : MethodBase
    {
        /// <summary>Initializes the internal methods for an OpenVK client.</summary>
        public Internal(OpenVkApi api) : base(api, "internal") { }

        /// <summary>Returns client notices. The reference OpenVK implementation returns an empty array.</summary>
        [AllowAnonymous]
        public Task<JArray> GetNotificationsAsync(string device = null, string os = null,
            string appVersion = null, string locale = null, CancellationToken ct = default)
        {
            return GetAsync<JArray>("getNotifications", new RequestParams()
                .Add("device", device)
                .Add("os", os)
                .Add("app_version", appVersion)
                .Add("locale", locale)
                .ToDictionary(), ct);
        }
    }
}
