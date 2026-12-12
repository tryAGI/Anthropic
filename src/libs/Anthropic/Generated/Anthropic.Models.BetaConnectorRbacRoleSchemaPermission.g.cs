
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `allow` (members need not approve each tool call), `ask` (members approve tool calls), `blocked` (the role does not grant the connector), `custom` (the role grants some of the connector's tools individually) or `unknown` (this endpoint did not read the role's grants, because the role holds more permissions than this endpoint reads or was no longer found when its grants were read; list them with the List RBAC Role Permissions endpoint).
    /// </summary>
    public enum BetaConnectorRbacRoleSchemaPermission
    {
        /// <summary>
        ///
        /// </summary>
        Allow,
        /// <summary>
        ///
        /// </summary>
        Ask,
        /// <summary>
        ///
        /// </summary>
        Blocked,
        /// <summary>
        ///
        /// </summary>
        Custom,
        /// <summary>
        ///
        /// </summary>
        Unknown,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorRbacRoleSchemaPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRbacRoleSchemaPermission value)
        {
            return value switch
            {
                BetaConnectorRbacRoleSchemaPermission.Allow => "allow",
                BetaConnectorRbacRoleSchemaPermission.Ask => "ask",
                BetaConnectorRbacRoleSchemaPermission.Blocked => "blocked",
                BetaConnectorRbacRoleSchemaPermission.Custom => "custom",
                BetaConnectorRbacRoleSchemaPermission.Unknown => "unknown",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRbacRoleSchemaPermission? ToEnum(string value)
        {
            return value switch
            {
                "allow" => BetaConnectorRbacRoleSchemaPermission.Allow,
                "ask" => BetaConnectorRbacRoleSchemaPermission.Ask,
                "blocked" => BetaConnectorRbacRoleSchemaPermission.Blocked,
                "custom" => BetaConnectorRbacRoleSchemaPermission.Custom,
                "unknown" => BetaConnectorRbacRoleSchemaPermission.Unknown,
                _ => null,
            };
        }
    }
}