
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginOwnerType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        User,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaPluginOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginOwnerType value)
        {
            return value switch
            {
                BetaPluginOwnerType.Organization => "organization",
                BetaPluginOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => BetaPluginOwnerType.Organization,
                "user" => BetaPluginOwnerType.User,
                _ => null,
            };
        }
    }
}