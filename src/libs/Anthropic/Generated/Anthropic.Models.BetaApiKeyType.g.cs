
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Type of an API key.
    /// </summary>
    public enum BetaApiKeyType
    {
        /// <summary>
        ///
        /// </summary>
        LegacyAdmin,
        /// <summary>
        ///
        /// </summary>
        LegacyWorkspace,
        /// <summary>
        ///
        /// </summary>
        ServiceAccount,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaApiKeyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaApiKeyType value)
        {
            return value switch
            {
                BetaApiKeyType.LegacyAdmin => "legacy_admin",
                BetaApiKeyType.LegacyWorkspace => "legacy_workspace",
                BetaApiKeyType.ServiceAccount => "service_account",
                BetaApiKeyType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaApiKeyType? ToEnum(string value)
        {
            return value switch
            {
                "legacy_admin" => BetaApiKeyType.LegacyAdmin,
                "legacy_workspace" => BetaApiKeyType.LegacyWorkspace,
                "service_account" => BetaApiKeyType.ServiceAccount,
                "user" => BetaApiKeyType.User,
                _ => null,
            };
        }
    }
}