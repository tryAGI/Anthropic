
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginShareTargetDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Organization,
        /// <summary>
        ///
        /// </summary>
        OrganizationMember,
        /// <summary>
        ///
        /// </summary>
        RbacGroup,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PluginShareTargetDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginShareTargetDiscriminatorType value)
        {
            return value switch
            {
                PluginShareTargetDiscriminatorType.Organization => "organization",
                PluginShareTargetDiscriminatorType.OrganizationMember => "organization_member",
                PluginShareTargetDiscriminatorType.RbacGroup => "rbac_group",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginShareTargetDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => PluginShareTargetDiscriminatorType.Organization,
                "organization_member" => PluginShareTargetDiscriminatorType.OrganizationMember,
                "rbac_group" => PluginShareTargetDiscriminatorType.RbacGroup,
                _ => null,
            };
        }
    }
}