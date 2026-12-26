
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaClaudeTagBundleCredentialAuthDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AnthropicOidc,
        /// <summary>
        ///
        /// </summary>
        AwsSigv4,
        /// <summary>
        ///
        /// </summary>
        Basic,
        /// <summary>
        ///
        /// </summary>
        Bearer,
        /// <summary>
        ///
        /// </summary>
        BodyParam,
        /// <summary>
        ///
        /// </summary>
        GcpIap,
        /// <summary>
        ///
        /// </summary>
        GcpServiceAccountKey,
        /// <summary>
        ///
        /// </summary>
        McpOauth,
        /// <summary>
        ///
        /// </summary>
        Oauth2AuthorizationCode,
        /// <summary>
        ///
        /// </summary>
        Oauth2ClientCredentials,
        /// <summary>
        ///
        /// </summary>
        Oauth2JwtBearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaClaudeTagBundleCredentialAuthDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaClaudeTagBundleCredentialAuthDiscriminatorType value)
        {
            return value switch
            {
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.AnthropicOidc => "anthropic_oidc",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.AwsSigv4 => "aws_sigv4",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.BodyParam => "body_param",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpIap => "gcp_iap",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpServiceAccountKey => "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.McpOauth => "mcp_oauth",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2AuthorizationCode => "oauth2_authorization_code",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2ClientCredentials => "oauth2_client_credentials",
                BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2JwtBearer => "oauth2_jwt_bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "anthropic_oidc" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.AnthropicOidc,
                "aws_sigv4" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.AwsSigv4,
                "basic" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.Basic,
                "bearer" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.Bearer,
                "body_param" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.BodyParam,
                "gcp_iap" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpIap,
                "gcp_service_account_key" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpServiceAccountKey,
                "mcp_oauth" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.McpOauth,
                "oauth2_authorization_code" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2AuthorizationCode,
                "oauth2_client_credentials" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2ClientCredentials,
                "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2JwtBearer,
                _ => null,
            };
        }
    }
}