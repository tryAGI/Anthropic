
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Type of an API key.
    /// </summary>
    public enum ApiKeyType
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
    public static class ApiKeyTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ApiKeyType value)
        {
            return value switch
            {
                ApiKeyType.LegacyAdmin => "legacy_admin",
                ApiKeyType.LegacyWorkspace => "legacy_workspace",
                ApiKeyType.ServiceAccount => "service_account",
                ApiKeyType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ApiKeyType? ToEnum(string value)
        {
            return value switch
            {
                "legacy_admin" => ApiKeyType.LegacyAdmin,
                "legacy_workspace" => ApiKeyType.LegacyWorkspace,
                "service_account" => ApiKeyType.ServiceAccount,
                "user" => ApiKeyType.User,
                _ => null,
            };
        }
    }
}