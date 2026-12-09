namespace OpenVkNetApi.Models.Auth
{
    /// <summary>
    /// Optional client registration and token reuse parameters for the OpenVK /token route.
    /// </summary>
    public class TokenLoginOptions
    {
        /// <summary>Display name to use for client registration.</summary>
        public string ClientName { get; set; }
        /// <summary>ID of a registered client, when supplied by the instance.</summary>
        public int? ClientId { get; set; }
        /// <summary>OAuth grant type. Defaults to password.</summary>
        public string GrantType { get; set; } = "password";
        /// <summary>Code to submit in response to a two-factor challenge.</summary>
        public string TwoFactorCode { get; set; }
        /// <summary>Allows the server to reuse an existing token when supported.</summary>
        public bool AcceptsStale { get; set; }
    }
}
