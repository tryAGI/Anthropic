
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The requests the organization's current members made for one directory connector,<br/>
    /// gathered into one object. It has no ID of its own and is addressed by<br/>
    /// `directory_connector.id`.
    /// </summary>
    public sealed partial class BetaConnectorRequestSchema
    {
        /// <summary>
        /// Whether a Connector Request Block is set on the connector, so that members cannot ask for it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("blocked")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Blocked { get; set; }

        /// <summary>
        /// ID of the organization's Connector for this listing (prefixed `mcpsrv_`), however it was added. null while the organization has none, including after it removed one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("connector_id")]
        public string? ConnectorId { get; set; }

        /// <summary>
        /// RFC 3339 datetime string: when the earliest of its current requesters asked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The directory connector the members asked for.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_connector")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaDirectoryConnectorSchema DirectoryConnector { get; set; }

        /// <summary>
        /// RFC 3339 datetime string: when a member most recently asked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("latest_requested_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime LatestRequestedAt { get; set; }

        /// <summary>
        /// Identifies the decision that `status` reports (prefixed `rsln_`); the same on every requester that decision answered. null while `pending`, or when that decision was made before decisions had identifiers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution_id")]
        public string? ResolutionId { get; set; }

        /// <summary>
        /// RFC 3339 datetime string: when the decision that `status` reports was made; null while `pending`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_at")]
        public global::System.DateTime? ResolvedAt { get; set; }

        /// <summary>
        /// Who made the decision that `status` reports: an `api_actor` for an Admin API key, named even after the key is deleted, or a `user_actor` for an owner in claude.ai. null while `pending`, when the deciding owner has left the organization or deleted their account, or when Anthropic enabled the connector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_by")]
        public global::Anthropic.BetaConnectorRequestResolvedBy? ResolvedBy { get; set; }

        /// <summary>
        /// `pending` while any member is waiting for a decision; otherwise the most recent decision, `approved` or `denied`, whether made through this API or in claude.ai. It reports the requests, not whether the connector is enabled now.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorRequestStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorRequestStatus Status { get; set; }

        /// <summary>
        /// Object type. Always `connector_request`.<br/>
        /// Default Value: connector_request
        /// </summary>
        /// <default>"connector_request"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector_request";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestSchema" /> class.
        /// </summary>
        /// <param name="blocked">
        /// Whether a Connector Request Block is set on the connector, so that members cannot ask for it.
        /// </param>
        /// <param name="createdAt">
        /// RFC 3339 datetime string: when the earliest of its current requesters asked.
        /// </param>
        /// <param name="directoryConnector">
        /// The directory connector the members asked for.
        /// </param>
        /// <param name="latestRequestedAt">
        /// RFC 3339 datetime string: when a member most recently asked.
        /// </param>
        /// <param name="status">
        /// `pending` while any member is waiting for a decision; otherwise the most recent decision, `approved` or `denied`, whether made through this API or in claude.ai. It reports the requests, not whether the connector is enabled now.
        /// </param>
        /// <param name="connectorId">
        /// ID of the organization's Connector for this listing (prefixed `mcpsrv_`), however it was added. null while the organization has none, including after it removed one.
        /// </param>
        /// <param name="resolutionId">
        /// Identifies the decision that `status` reports (prefixed `rsln_`); the same on every requester that decision answered. null while `pending`, or when that decision was made before decisions had identifiers.
        /// </param>
        /// <param name="resolvedAt">
        /// RFC 3339 datetime string: when the decision that `status` reports was made; null while `pending`.
        /// </param>
        /// <param name="resolvedBy">
        /// Who made the decision that `status` reports: an `api_actor` for an Admin API key, named even after the key is deleted, or a `user_actor` for an owner in claude.ai. null while `pending`, when the deciding owner has left the organization or deleted their account, or when Anthropic enabled the connector.
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector_request`.<br/>
        /// Default Value: connector_request
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestSchema(
            bool blocked,
            global::System.DateTime createdAt,
            global::Anthropic.BetaDirectoryConnectorSchema directoryConnector,
            global::System.DateTime latestRequestedAt,
            global::Anthropic.BetaConnectorRequestStatus status,
            string? connectorId,
            string? resolutionId,
            global::System.DateTime? resolvedAt,
            global::Anthropic.BetaConnectorRequestResolvedBy? resolvedBy,
            string type = "connector_request")
        {
            this.Blocked = blocked;
            this.ConnectorId = connectorId;
            this.CreatedAt = createdAt;
            this.DirectoryConnector = directoryConnector ?? throw new global::System.ArgumentNullException(nameof(directoryConnector));
            this.LatestRequestedAt = latestRequestedAt;
            this.ResolutionId = resolutionId;
            this.ResolvedAt = resolvedAt;
            this.ResolvedBy = resolvedBy;
            this.Status = status;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestSchema" /> class.
        /// </summary>
        public BetaConnectorRequestSchema()
        {
        }

    }
}