
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum ShareListTargetType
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
    public static class ShareListTargetTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ShareListTargetType value)
        {
            return value switch
            {
                ShareListTargetType.Organization => "organization",
                ShareListTargetType.OrganizationMember => "organization_member",
                ShareListTargetType.RbacGroup => "rbac_group",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ShareListTargetType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => ShareListTargetType.Organization,
                "organization_member" => ShareListTargetType.OrganizationMember,
                "rbac_group" => ShareListTargetType.RbacGroup,
                _ => null,
            };
        }
    }
}