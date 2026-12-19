
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginOwnerDiscriminatorType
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
    public static class PluginOwnerDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginOwnerDiscriminatorType value)
        {
            return value switch
            {
                PluginOwnerDiscriminatorType.Organization => "organization",
                PluginOwnerDiscriminatorType.User => "user",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginOwnerDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PluginOwnerDiscriminatorType.Organization,
                "user" => PluginOwnerDiscriminatorType.User,
                _ => null,
            };
        }
    }
}