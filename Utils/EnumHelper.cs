using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Provides utility methods for working with enums, especially those marked with <see cref="FlagsAttribute"/> and <see cref="DescriptionAttribute"/>.
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// Converts an enum flags value into a comma-separated string of its Description attributes.
        /// If a DescriptionAttribute is not found, the enum member's name (lowercase) is used.
        /// </summary>
        /// <typeparam name="T">The enum type.</typeparam>
        /// <param name="enumValue">The enum flags value.</param>
        /// <returns>A comma-separated string of descriptions or enum member names.</returns>
        public static string GetEnumFlagsDescription<T>(T enumValue) where T : Enum
        {
            if (enumValue == null)
                return string.Empty;

            var type = enumValue.GetType();
            var result = new StringBuilder();
            var seenBits = new HashSet<ulong>();
            var enumValues = Enum.GetValues(type);

            foreach (Enum value in enumValues)
            {
                ulong bits = ToUInt64(value);
                if (bits == 0 || (bits & (bits - 1)) != 0 || !seenBits.Add(bits))
                    continue; // Skip None, composite flags, and duplicate aliases

                if (enumValue.HasFlag(value))
                {
                    if (result.Length > 0)
                        result.Append(",");

                    string name = value.ToString();
                    var field = type.GetRuntimeField(name);
                    var attributes = field?.GetCustomAttributes(typeof(DescriptionAttribute), false);
                    var description = attributes != null && attributes.Any()
                        ? ((DescriptionAttribute)attributes.First()).Description
                        : name.ToLowerInvariant();
                    result.Append(description);
                }
            }

            return result.ToString();
        }

        internal static ulong ToUInt64(Enum value)
        {
            var underlying = Enum.GetUnderlyingType(value.GetType());
            if (underlying == typeof(ulong))
                return Convert.ToUInt64(value, CultureInfo.InvariantCulture);

            return unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture));
        }
    }
}
