
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginInstallationTargetDiscriminatorType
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
    public static class BetaPluginInstallationTargetDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginInstallationTargetDiscriminatorType value)
        {
            return value switch
            {
                BetaPluginInstallationTargetDiscriminatorType.Organization => "organization",
                BetaPluginInstallationTargetDiscriminatorType.RbacGroup => "rbac_group",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginInstallationTargetDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => BetaPluginInstallationTargetDiscriminatorType.Organization,
                "rbac_group" => BetaPluginInstallationTargetDiscriminatorType.RbacGroup,
                _ => null,
            };
        }
    }
}