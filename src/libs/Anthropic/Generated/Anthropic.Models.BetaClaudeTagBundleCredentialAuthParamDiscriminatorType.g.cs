
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaClaudeTagBundleCredentialAuthParamDiscriminatorType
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
    public static class BetaClaudeTagBundleCredentialAuthParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaClaudeTagBundleCredentialAuthParamDiscriminatorType value)
        {
            return value switch
            {
                BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Basic => "basic",
                BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Bearer => "bearer",
                BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.GcpServiceAccountKey => "gcp_service_account_key",
                BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Oauth2JwtBearer => "oauth2_jwt_bearer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaClaudeTagBundleCredentialAuthParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "basic" => BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Basic,
                "bearer" => BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Bearer,
                "gcp_service_account_key" => BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.GcpServiceAccountKey,
                "oauth2_jwt_bearer" => BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Oauth2JwtBearer,
                _ => null,
            };
        }
    }
}