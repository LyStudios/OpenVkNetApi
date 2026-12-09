using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Reflection;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// A convenient builder and converter for parameters of OpenVK API methods.
    /// </summary>
    public class RequestParams
    {
        private readonly Dictionary<string, string> _parameters = new Dictionary<string, string>();

        // Cache for reflection results to improve performance
        private static readonly ConcurrentDictionary<Type, List<PropertyInfo>> _propertyCache = new ConcurrentDictionary<Type, List<PropertyInfo>>();

        /// <summary>
        /// Adds a parameter to the request. Formats enums, collections, and primitives cleanly.
        /// </summary>
        public RequestParams Add(string key, object value)
        {
            if (value == null) return this;

            string stringVal = FormatValue(value);
            if (!string.IsNullOrEmpty(stringVal))
            {
                _parameters[key] = stringVal;
            }
            return this;
        }

        internal RequestParams AddAllowEmpty(string key, string value)
        {
            if (value != null)
                _parameters[key] = value;

            return this;
        }

        private static string FormatValue(object value)
        {
            if (value is bool boolean)
                return boolean ? "1" : "0";
            if (value is Enum flags && flags.GetType().GetTypeInfo().IsDefined(typeof(FlagsAttribute), false))
                return EnumHelper.GetEnumFlagsDescription(flags);
            if (value is IEnumerable<int> integers)
                return string.Join(",", integers.Select(number => number.ToString(CultureInfo.InvariantCulture)));
            if (value is IEnumerable<long> longs)
                return string.Join(",", longs.Select(number => number.ToString(CultureInfo.InvariantCulture)));
            if (value is IEnumerable<string> strings)
                return string.Join(",", strings);
            return System.Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Adds a flags enum parameter (like UserFields or GroupFields) to the request.
        /// Automatically formats as comma-separated lowercase descriptions.
        /// </summary>
        public RequestParams Add(string key, Enum flags)
        {
            if (flags != null)
            {
                if (flags.GetType().GetTypeInfo().IsDefined(typeof(FlagsAttribute), false))
                {
                    if (EnumHelper.ToUInt64(flags) != 0)
                    {
                        string str = EnumHelper.GetEnumFlagsDescription(flags);
                        if (!string.IsNullOrEmpty(str))
                        {
                            _parameters[key] = str;
                        }
                    }
                }
                else
                {
                    string str = Convert.ToString(flags, CultureInfo.InvariantCulture);
                    if (!string.IsNullOrEmpty(str))
                        _parameters[key] = str;
                }
            }
            return this;
        }

        /// <summary>
        /// Returns a copy of the parameter dictionary.
        /// </summary>
        public Dictionary<string, string> ToDictionary() => new Dictionary<string, string>(_parameters);

        /// <summary>
        /// Converts an object to a dictionary of parameters using reflection,
        /// honoring custom ApiParameter attributes.
        /// </summary>
        /// <param name="obj">The object to convert.</param>
        /// <returns>A dictionary of parameters.</returns>
        public static Dictionary<string, string> FromObject(object obj)
        {
            var dictionary = new Dictionary<string, string>();
            if (obj == null)
                return dictionary;

            var type = obj.GetType();

            if (!_propertyCache.TryGetValue(type, out var properties))
            {
                properties = type.GetRuntimeProperties()
                                 .Where(p => p.GetMethod != null && p.GetMethod.IsPublic && !p.GetMethod.IsStatic &&
                                             p.GetIndexParameters().Length == 0 &&
                                             p.GetCustomAttribute<ApiIgnoreAttribute>() == null)
                                 .ToList();
                _propertyCache[type] = properties;
            }

            foreach (var prop in properties)
            {
                var value = prop.GetValue(obj);
                if (value == null) continue;

                var paramNameAttr = prop.GetCustomAttribute<ApiParameterAttribute>();
                var key = paramNameAttr?.Name ?? prop.Name;

                var formatAttr = prop.GetCustomAttribute<ApiParameterFormatAttribute>();
                string stringValue;
                if (formatAttr?.Format == ParameterFormat.IntegerFromBool)
                {
                    if (!(value is bool boolean))
                        continue;
                    stringValue = boolean ? "1" : "0";
                }
                else
                {
                    stringValue = FormatValue(value);
                }

                if (!string.IsNullOrEmpty(stringValue))
                {
                    dictionary[key] = stringValue;
                }
            }
            return dictionary;
        }
    }
}
