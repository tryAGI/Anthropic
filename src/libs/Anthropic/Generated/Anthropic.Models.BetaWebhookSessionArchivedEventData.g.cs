
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
    public sealed partial class BetaWebhookSessionArchivedEventData
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session.archived"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
        public string Type { get; set; } = "session.archived";

        /// <summary>
        /// ID of the resource named by the prefix of `type`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
        public required string Id { get; set; }

        /// <summary>
        /// ID of the session that triggered the event.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
        public required string SessionId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("organization_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
        public required string OrganizationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        [global::System.Obsolete("This event is never sent. Use `session.status_terminated` instead.")]
        public required string WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebhookSessionArchivedEventData" /> class.
        /// </summary>
        /// <param name="id">
        /// ID of the resource named by the prefix of `type`.
        /// </param>
        /// <param name="sessionId">
        /// ID of the session that triggered the event.
        /// </param>
        /// <param name="organizationId"></param>
        /// <param name="workspaceId"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWebhookSessionArchivedEventData(
            string id,
            string sessionId,
            string organizationId,
            string workspaceId,
            string type = "session.archived")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.SessionId = sessionId ?? throw new global::System.ArgumentNullException(nameof(sessionId));
            this.OrganizationId = organizationId ?? throw new global::System.ArgumentNullException(nameof(organizationId));
            this.WorkspaceId = workspaceId ?? throw new global::System.ArgumentNullException(nameof(workspaceId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWebhookSessionArchivedEventData" /> class.
        /// </summary>
        public BetaWebhookSessionArchivedEventData()
        {
        }

    }
}