using System;

namespace OpenVkNetApi.Utils
{
    /// <summary>
    /// Specifies the name of the parameter when sent to the API.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ApiParameterAttribute : Attribute
    {
        /// <summary>The parameter name used in API requests.</summary>
        public string Name { get; }
        /// <summary>Specifies a custom wire name for a request parameter.</summary>
        public ApiParameterAttribute(string name) { Name = name; }
    }
}
