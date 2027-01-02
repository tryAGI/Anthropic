
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginInstallationTargetDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        RbacGroup,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginInstallationTargetDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginInstallationTargetDiscriminatorType value)
        {
            return value switch
            {
                PluginInstallationTargetDiscriminatorType.Organization => "organization",
                PluginInstallationTargetDiscriminatorType.RbacGroup => "rbac_group",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginInstallationTargetDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PluginInstallationTargetDiscriminatorType.Organization,
                "rbac_group" => PluginInstallationTargetDiscriminatorType.RbacGroup,
                _ => null,
            };
        }
    }
}