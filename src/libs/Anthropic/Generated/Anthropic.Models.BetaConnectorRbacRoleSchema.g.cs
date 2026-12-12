
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One of the organization's RBAC Roles paired with what it grants for the connector.<br/>
    /// RBAC Roles limit only members whose organization role is `managed`, who can use the<br/>
    /// connector when any RBAC Role they hold grants it, and the connector's `enabled`<br/>
    /// switch and `tool_policies` still apply.
    /// </summary>
    public sealed partial class BetaConnectorRbacRoleSchema
    {
        /// <summary>
        /// Tagged ID of the connector (`mcpsrv_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connector_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConnectorId { get; set; }

        /// <summary>
        /// null when `permission` is `blocked` or `unknown`; otherwise `connector` when a tool-access grant of the role is on this connector or one of its tools, and `all_connectors` when only the role's grant on all connectors grants it. It says where a grant exists, not which grant set the level.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("granted_via")]
        public global::Anthropic.BetaConnectorRbacRoleSchemaGrantedVia? GrantedVia { get; set; }

        /// <summary>
        /// `allow` (members need not approve each tool call), `ask` (members approve tool calls), `blocked` (the role does not grant the connector), `custom` (the role grants some of the connector's tools individually) or `unknown` (this endpoint did not read the role's grants, because the role holds more permissions than this endpoint reads or was no longer found when its grants were read; list them with the List RBAC Role Permissions endpoint).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permission")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorRbacRoleSchemaPermissionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorRbacRoleSchemaPermission Permission { get; set; }

        /// <summary>
        /// Tagged ID of the RBAC Role (`rbac_role_` prefix), as the RBAC Roles endpoints list it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rbac_role_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RbacRoleId { get; set; }

        /// <summary>
        /// Object type. Always `connector_rbac_role`.<br/>
        /// Default Value: connector_rbac_role
        /// </summary>
        /// <default>"connector_rbac_role"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector_rbac_role";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRbacRoleSchema" /> class.
        /// </summary>
        /// <param name="connectorId">
        /// Tagged ID of the connector (`mcpsrv_` prefix).
        /// </param>
        /// <param name="permission">
        /// `allow` (members need not approve each tool call), `ask` (members approve tool calls), `blocked` (the role does not grant the connector), `custom` (the role grants some of the connector's tools individually) or `unknown` (this endpoint did not read the role's grants, because the role holds more permissions than this endpoint reads or was no longer found when its grants were read; list them with the List RBAC Role Permissions endpoint).
        /// </param>
        /// <param name="rbacRoleId">
        /// Tagged ID of the RBAC Role (`rbac_role_` prefix), as the RBAC Roles endpoints list it.
        /// </param>
        /// <param name="grantedVia">
        /// null when `permission` is `blocked` or `unknown`; otherwise `connector` when a tool-access grant of the role is on this connector or one of its tools, and `all_connectors` when only the role's grant on all connectors grants it. It says where a grant exists, not which grant set the level.
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector_rbac_role`.<br/>
        /// Default Value: connector_rbac_role
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRbacRoleSchema(
            string connectorId,
            global::Anthropic.BetaConnectorRbacRoleSchemaPermission permission,
            string rbacRoleId,
            global::Anthropic.BetaConnectorRbacRoleSchemaGrantedVia? grantedVia,
            string type = "connector_rbac_role")
        {
            this.ConnectorId = connectorId ?? throw new global::System.ArgumentNullException(nameof(connectorId));
            this.GrantedVia = grantedVia;
            this.Permission = permission;
            this.RbacRoleId = rbacRoleId ?? throw new global::System.ArgumentNullException(nameof(rbacRoleId));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRbacRoleSchema" /> class.
        /// </summary>
        public BetaConnectorRbacRoleSchema()
        {
        }

    }
}