using System;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Specifies a custom format for converting a property's value to a string.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ApiParameterFormatAttribute : Attribute
    {
        /// <summary>The format to use when serializing the value.</summary>
        public ParameterFormat Format { get; }
        /// <summary>Specifies how a request parameter is serialized.</summary>
        public ApiParameterFormatAttribute(ParameterFormat format) { Format = format; }
    }
}
