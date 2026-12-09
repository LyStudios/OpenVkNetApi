using System;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenVkNetApi.Models;

namespace OpenVkNetApi.Utils
{
    internal static class ResponseJson
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MaxDepth = 64,
            DateParseHandling = DateParseHandling.None,
            CheckAdditionalContent = true
        };

        private static JsonSerializer CreateSerializer() => JsonSerializer.Create(Settings);

        internal static T Deserialize<T>(string json)
        {
            using (var input = new StringReader(json))
            using (var reader = new JsonTextReader(input))
            {
                reader.MaxDepth = Settings.MaxDepth;
                reader.DateParseHandling = Settings.DateParseHandling;
                return CreateSerializer().Deserialize<T>(reader);
            }
        }

        internal static string Serialize(object value)
        {
            using (var output = new StringWriter(CultureInfo.InvariantCulture))
            using (var writer = new JsonTextWriter(output))
            {
                CreateSerializer().Serialize(writer, value);
                return output.ToString();
            }
        }

        internal static JToken FromObject(object value)
        {
            return value == null ? JValue.CreateNull() : JToken.FromObject(value, CreateSerializer());
        }

        internal static T Convert<T>(JToken token)
        {
            return token.ToObject<T>(CreateSerializer());
        }

        internal static int? TryGetInt(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
                return null;
            if (token.Type == JTokenType.Integer)
            {
                var value = token.Value<long>();
                return value >= int.MinValue && value <= int.MaxValue ? (int)value : (int?)null;
            }
            if (token.Type == JTokenType.Boolean)
                return token.Value<bool>() ? 1 : 0;
            if (token.Type == JTokenType.String &&
                int.TryParse(token.Value<string>(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            return null;
        }

        internal static long? TryGetLong(JToken token)
        {
            if (token == null || token.Type == JTokenType.Null || token.Type == JTokenType.Undefined)
                return null;
            if (token.Type == JTokenType.Integer)
                return token.Value<long>();
            if (token.Type == JTokenType.Boolean)
                return token.Value<bool>() ? 1L : 0L;
            if (token.Type == JTokenType.String &&
                long.TryParse(token.Value<string>(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                return parsed;

            return null;
        }

        internal static JArray NormalizeEntityIdArray(JArray items)
        {
            if (items == null)
                return null;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i]?.Type == JTokenType.Integer)
                    items[i] = new JObject { ["id"] = items[i].DeepClone() };
            }

            return items;
        }

        internal static int GetSuccessCode(JToken response)
        {
            var code = response is JObject payload ? payload["success"] : response;
            if (code?.Type == JTokenType.Boolean)
                return code.Value<bool>() ? 1 : 0;
            if (code?.Type == JTokenType.Integer)
                return code.Value<int>();

            throw new OvkApiException(-1, "The server returned an invalid success code.");
        }

        internal static ApiError GetApiError(JObject envelope)
        {
            if (envelope["error"] is JObject nestedError)
                return Convert<ApiError>(nestedError);

            if (envelope["error_code"] != null || envelope["error"]?.Type == JTokenType.String ||
                envelope["error_msg"] != null || envelope["error_description"] != null)
                return Convert<ApiError>(envelope);

            return null;
        }
    }
}
