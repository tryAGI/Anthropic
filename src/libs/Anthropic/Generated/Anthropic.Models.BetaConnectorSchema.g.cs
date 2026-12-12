
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A remote MCP server the organization has added. `enabled` is false exactly when<br/>
    /// `tool_policies` has a `*` entry of `blocked`, and `installation_source` is<br/>
    /// `directory` exactly when `directory_connector` is set.
    /// </summary>
    public sealed partial class BetaConnectorSchema
    {
        /// <summary>
        /// RFC 3339 datetime string: when the organization added the connector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Who added the connector: a `user_actor` for a member, an `api_actor` for an Admin API key, or a `system_actor` for an automated Anthropic process (see its `service`). null when this is not known: a connector at the URL of one of the default connectors Anthropic adds to organizations, added before 2026-07-01 UTC, when either Anthropic or a member may have added it; or, rarely, one added by an account that no longer exists. A `user_actor`'s `name` and `email_address` are null once the person has left the organization or deleted their account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by")]
        public global::Anthropic.CreatedByVariant13? CreatedBy { get; set; }

        /// <summary>
        /// The directory listing the connector was added from; null for a custom connector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_connector")]
        public global::Anthropic.BetaDirectoryConnectorSchema? DirectoryConnector { get; set; }

        /// <summary>
        /// The owner's on/off switch: false exactly when `tool_policies` has a `*` entry of `blocked`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Tagged ID of the connector (`mcpsrv_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// `directory` when added from a directory listing, otherwise `custom`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("installation_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorSchemaInstallationSourceJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorSchemaInstallationSource InstallationSource { get; set; }

        /// <summary>
        /// Whether managed sign-in through the organization's identity provider is on.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("managed_auth")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ManagedAuth { get; set; }

        /// <summary>
        /// Display name; null when it cannot currently be read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The most the owner lets members allow for each tool. A tool without an entry is unrestricted; `*` comes first, then entries by `tool_name`, each name once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_policies")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorToolPolicySchema> ToolPolicies { get; set; }

        /// <summary>
        /// Object type. Always `connector`.<br/>
        /// Default Value: connector
        /// </summary>
        /// <default>"connector"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector";

        /// <summary>
        /// RFC 3339 datetime string: when the connector's name, URL or other settings last changed. Setting a tool restriction alone does not change it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Who last changed the connector's own settings; null until someone has, or when the last change was Anthropic's. A `user_actor`'s `name` and `email_address` follow the same rule as on `created_by`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_by")]
        public global::Anthropic.UpdatedByVariant1? UpdatedBy { get; set; }

        /// <summary>
        /// The origin (scheme://host[:port]) of the connector's URL, never its path or query; null when the stored URL has no publishable origin.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorSchema" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 datetime string: when the organization added the connector.
        /// </param>
        /// <param name="enabled">
        /// The owner's on/off switch: false exactly when `tool_policies` has a `*` entry of `blocked`.
        /// </param>
        /// <param name="id">
        /// Tagged ID of the connector (`mcpsrv_` prefix).
        /// </param>
        /// <param name="installationSource">
        /// `directory` when added from a directory listing, otherwise `custom`.
        /// </param>
        /// <param name="managedAuth">
        /// Whether managed sign-in through the organization's identity provider is on.
        /// </param>
        /// <param name="toolPolicies">
        /// The most the owner lets members allow for each tool. A tool without an entry is unrestricted; `*` comes first, then entries by `tool_name`, each name once.
        /// </param>
        /// <param name="updatedAt">
        /// RFC 3339 datetime string: when the connector's name, URL or other settings last changed. Setting a tool restriction alone does not change it.
        /// </param>
        /// <param name="createdBy">
        /// Who added the connector: a `user_actor` for a member, an `api_actor` for an Admin API key, or a `system_actor` for an automated Anthropic process (see its `service`). null when this is not known: a connector at the URL of one of the default connectors Anthropic adds to organizations, added before 2026-07-01 UTC, when either Anthropic or a member may have added it; or, rarely, one added by an account that no longer exists. A `user_actor`'s `name` and `email_address` are null once the person has left the organization or deleted their account.
        /// </param>
        /// <param name="directoryConnector">
        /// The directory listing the connector was added from; null for a custom connector.
        /// </param>
        /// <param name="name">
        /// Display name; null when it cannot currently be read.
        /// </param>
        /// <param name="updatedBy">
        /// Who last changed the connector's own settings; null until someone has, or when the last change was Anthropic's. A `user_actor`'s `name` and `email_address` follow the same rule as on `created_by`.
        /// </param>
        /// <param name="url">
        /// The origin (scheme://host[:port]) of the connector's URL, never its path or query; null when the stored URL has no publishable origin.
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector`.<br/>
        /// Default Value: connector
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorSchema(
            global::System.DateTime createdAt,
            bool enabled,
            string id,
            global::Anthropic.BetaConnectorSchemaInstallationSource installationSource,
            bool managedAuth,
            global::System.Collections.Generic.IList<global::Anthropic.BetaConnectorToolPolicySchema> toolPolicies,
            global::System.DateTime updatedAt,
            global::Anthropic.CreatedByVariant13? createdBy,
            global::Anthropic.BetaDirectoryConnectorSchema? directoryConnector,
            string? name,
            global::Anthropic.UpdatedByVariant1? updatedBy,
            string? url,
            string type = "connector")
        {
            this.CreatedAt = createdAt;
            this.CreatedBy = createdBy;
            this.DirectoryConnector = directoryConnector;
            this.Enabled = enabled;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.InstallationSource = installationSource;
            this.ManagedAuth = managedAuth;
            this.Name = name;
            this.ToolPolicies = toolPolicies ?? throw new global::System.ArgumentNullException(nameof(toolPolicies));
            this.Type = type;
            this.UpdatedAt = updatedAt;
            this.UpdatedBy = updatedBy;
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorSchema" /> class.
        /// </summary>
        public BetaConnectorSchema()
        {
        }

    }
}