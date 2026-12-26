
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType
    {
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
        GcpServiceAccountKey,
        /// <summary>
        ///
        /// </summary>
        Oauth2JwtBearer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType value)
        {
            return value switch
            {
                BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.GcpServiceAccountKey => "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Oauth2JwtBearer => "oauth2_jwt_bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Basic,
                "bearer" => BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Bearer,
                "gcp_service_account_key" => BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.GcpServiceAccountKey,
                "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Oauth2JwtBearer,
                _ => null,
            };
        }
    }
}