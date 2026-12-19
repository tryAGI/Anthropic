
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginOwnerType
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
    public static class PluginOwnerTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginOwnerType value)
        {
            return value switch
            {
                PluginOwnerType.Organization => "organization",
                PluginOwnerType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginOwnerType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PluginOwnerType.Organization,
                "user" => PluginOwnerType.User,
                _ => null,
            };
        }
    }
}