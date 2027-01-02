
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An access token that Claude Tag gets with a signed JWT (RFC 7523).
    /// </summary>
    public sealed partial class BetaClaudeTagBundleCredentialOauth2JwtBearerAuth
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"oauth2_jwt_bearer"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "oauth2_jwt_bearer";

        /// <summary>
        /// The URL that exchanges the JWT for an access token.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token_endpoint")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string TokenEndpoint { get; set; }

        /// <summary>
        /// The JWT's `iss` claim.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("issuer")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Issuer { get; set; }

        /// <summary>
        /// The JWT's `sub` claim. Null when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject")]
        public string? Subject { get; set; }

        /// <summary>
        /// The JWT's `aud` claim.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audience")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Audience { get; set; }

        /// <summary>
        /// The JWT's `scope` claim. Null when it has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scope")]
        public string? Scope { get; set; }

        /// <summary>
        /// How many seconds each JWT is valid.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("jwt_lifetime_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int JwtLifetimeSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2JwtBearerAuth" /> class.
        /// </summary>
        /// <param name="tokenEndpoint">
        /// The URL that exchanges the JWT for an access token.
        /// </param>
        /// <param name="issuer">
        /// The JWT's `iss` claim.
        /// </param>
        /// <param name="audience">
        /// The JWT's `aud` claim.
        /// </param>
        /// <param name="jwtLifetimeSeconds">
        /// How many seconds each JWT is valid.
        /// </param>
        /// <param name="subject">
        /// The JWT's `sub` claim. Null when it has none.
        /// </param>
        /// <param name="scope">
        /// The JWT's `scope` claim. Null when it has none.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundleCredentialOauth2JwtBearerAuth(
            string tokenEndpoint,
            string issuer,
            string audience,
            int jwtLifetimeSeconds,
            string? subject,
            string? scope,
            string type = "oauth2_jwt_bearer")
        {
            this.Type = type;
            this.TokenEndpoint = tokenEndpoint ?? throw new global::System.ArgumentNullException(nameof(tokenEndpoint));
            this.Issuer = issuer ?? throw new global::System.ArgumentNullException(nameof(issuer));
            this.Subject = subject;
            this.Audience = audience ?? throw new global::System.ArgumentNullException(nameof(audience));
            this.Scope = scope;
            this.JwtLifetimeSeconds = jwtLifetimeSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundleCredentialOauth2JwtBearerAuth" /> class.
        /// </summary>
        public BetaClaudeTagBundleCredentialOauth2JwtBearerAuth()
        {
        }

    }
}