
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Org-level role. A token with `org:admin` scope can do only what the service account's roles allow. Rules granting `org:admin` are managed in the Console.
    /// </summary>
    public enum BetaServiceAccountOrganizationRole
    {
        /// <summary>
        /// admin` scope can do only what the service account's roles allow. Rules granting `org:admin` are managed in the Console.
        /// </summary>
        Admin,
        /// <summary>
        ///
        /// </summary>
        Developer,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaServiceAccountOrganizationRoleExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaServiceAccountOrganizationRole value)
        {
            return value switch
            {
                BetaServiceAccountOrganizationRole.Admin => "admin",
                BetaServiceAccountOrganizationRole.Developer => "developer",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaServiceAccountOrganizationRole? ToEnum(string value)
        {
            return value switch
            {
                "admin" => BetaServiceAccountOrganizationRole.Admin,
                "developer" => BetaServiceAccountOrganizationRole.Developer,
                _ => null,
            };
        }
    }
}