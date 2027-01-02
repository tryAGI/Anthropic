
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum InstallationSettingListTargetType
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
    public static class InstallationSettingListTargetTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this InstallationSettingListTargetType value)
        {
            return value switch
            {
                InstallationSettingListTargetType.Organization => "organization",
                InstallationSettingListTargetType.RbacGroup => "rbac_group",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static InstallationSettingListTargetType? ToEnum(string value)
        {
            return value switch
            {
                "organization" => InstallationSettingListTargetType.Organization,
                "rbac_group" => InstallationSettingListTargetType.RbacGroup,
                _ => null,
            };
        }
    }
}