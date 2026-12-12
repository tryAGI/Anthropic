
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// One member's request for the connector, listed under its Connector Request. A<br/>
    /// member who asked again after a decision appears once per request. It has no ID.
    /// </summary>
    public sealed partial class BetaConnectorRequestRequesterSchema
    {
        /// <summary>
        /// The member who asked, as a `user_actor`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.Actor4JsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.Actor4 Actor { get; set; }

        /// <summary>
        /// RFC 3339 datetime string: when the member asked.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The Connector Request this entry belongs to: the directory connector's ID (prefixed `mcpd_`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_connector_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DirectoryConnectorId { get; set; }

        /// <summary>
        /// Identifies the decision that answered this request (prefixed `rsln_`), as on a Connector Request's `resolution_id`, and null in the same cases.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolution_id")]
        public string? ResolutionId { get; set; }

        /// <summary>
        /// RFC 3339 datetime string: when this request was decided; null while `pending`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_at")]
        public global::System.DateTime? ResolvedAt { get; set; }

        /// <summary>
        /// Who decided this request, as on a Connector Request's `resolved_by`, and null in the same cases.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_by")]
        public global::Anthropic.BetaConnectorRequestResolvedBy? ResolvedBy { get; set; }

        /// <summary>
        /// `pending` until this request is decided, then `approved` or `denied`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorRequestStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorRequestStatus Status { get; set; }

        /// <summary>
        /// Object type. Always `connector_request_requester`.<br/>
        /// Default Value: connector_request_requester
        /// </summary>
        /// <default>"connector_request_requester"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector_request_requester";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestRequesterSchema" /> class.
        /// </summary>
        /// <param name="actor">
        /// The member who asked, as a `user_actor`.
        /// </param>
        /// <param name="createdAt">
        /// RFC 3339 datetime string: when the member asked.
        /// </param>
        /// <param name="directoryConnectorId">
        /// The Connector Request this entry belongs to: the directory connector's ID (prefixed `mcpd_`).
        /// </param>
        /// <param name="status">
        /// `pending` until this request is decided, then `approved` or `denied`.
        /// </param>
        /// <param name="resolutionId">
        /// Identifies the decision that answered this request (prefixed `rsln_`), as on a Connector Request's `resolution_id`, and null in the same cases.
        /// </param>
        /// <param name="resolvedAt">
        /// RFC 3339 datetime string: when this request was decided; null while `pending`.
        /// </param>
        /// <param name="resolvedBy">
        /// Who decided this request, as on a Connector Request's `resolved_by`, and null in the same cases.
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector_request_requester`.<br/>
        /// Default Value: connector_request_requester
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestRequesterSchema(
            global::Anthropic.Actor4 actor,
            global::System.DateTime createdAt,
            string directoryConnectorId,
            global::Anthropic.BetaConnectorRequestStatus status,
            string? resolutionId,
            global::System.DateTime? resolvedAt,
            global::Anthropic.BetaConnectorRequestResolvedBy? resolvedBy,
            string type = "connector_request_requester")
        {
            this.Actor = actor;
            this.CreatedAt = createdAt;
            this.DirectoryConnectorId = directoryConnectorId ?? throw new global::System.ArgumentNullException(nameof(directoryConnectorId));
            this.ResolutionId = resolutionId;
            this.ResolvedAt = resolvedAt;
            this.ResolvedBy = resolvedBy;
            this.Status = status;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestRequesterSchema" /> class.
        /// </summary>
        public BetaConnectorRequestRequesterSchema()
        {
        }

    }
}