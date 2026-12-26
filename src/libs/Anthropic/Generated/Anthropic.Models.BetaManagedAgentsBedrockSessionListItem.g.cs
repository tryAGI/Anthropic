
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A Managed Agents `session` on Amazon Bedrock, as the list of sessions returns it. This type has only these fields. Of a session's resources, a list shows only the memory stores, each as its type tag and two IDs. To read the other fields, such as `metadata`, `stats`, the full `agent` and every resource in full, retrieve the session by its `id`.<br/>
    /// Example: {"type":"session","id":"sesn_011CZkZAtmR3yMPDzynEDxu7","status":"idle","title":"Claim 2291","agent":{"id":"agent_011CZkYpogX7uDKUyvBTophP","version":1},"created_by_me":true,"usage":{"input_tokens":0,"output_tokens":0},"created_at":"2026-03-15T10:00:00Z","updated_at":"2026-03-15T10:00:00Z","archived_at":null,"resource_arn":null,"resources":[{"type":"memory_store","id":"sesrsc_011CZkZB2nPq8yVxKdE4wQ1a","memory_store_id":"memstore_01Wf3kQ8tZxB2mVr7HcJ4aNd"}]}
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionListItem
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"session"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "session";

        /// <summary>
        /// Unique identifier of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Current status of the session.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsSessionStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsSessionStatus Status { get; set; }

        /// <summary>
        /// Human-readable session title. Null until set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// The ID and the version of the agent that the session was created from. Retrieve the session to read its copy of the agent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsBedrockSessionListItemAgent Agent { get; set; }

        /// <summary>
        /// True when the caller that made this list request created the session. Otherwise false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_by_me")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CreatedByMe { get; set; }

        /// <summary>
        /// When the session was created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// When the session was last updated.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// When the session was archived. Null if not archived.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// ARN of the session itself, not of an IAM role. It never changes. Null for a session that was created without one.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_arn")]
        public string? ResourceArn { get; set; }

        /// <summary>
        /// Cumulative token usage for the session. A list returns only `input_tokens` and `output_tokens`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Anthropic.BetaManagedAgentsBedrockSessionListItemUsage? Usage { get; set; }

        /// <summary>
        /// The session's memory store resources, each as its type tag and two IDs. A list shows no other kind of resource: a session whose resources are all of other kinds has an empty list here. Retrieve the session to read every resource in full.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resources")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionListItemResource> Resources { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItem" /> class.
        /// </summary>
        /// <param name="id">
        /// Unique identifier of the session.
        /// </param>
        /// <param name="status">
        /// Current status of the session.
        /// </param>
        /// <param name="agent">
        /// The ID and the version of the agent that the session was created from. Retrieve the session to read its copy of the agent.
        /// </param>
        /// <param name="createdByMe">
        /// True when the caller that made this list request created the session. Otherwise false.
        /// </param>
        /// <param name="createdAt">
        /// When the session was created.
        /// </param>
        /// <param name="updatedAt">
        /// When the session was last updated.
        /// </param>
        /// <param name="resources">
        /// The session's memory store resources, each as its type tag and two IDs. A list shows no other kind of resource: a session whose resources are all of other kinds has an empty list here. Retrieve the session to read every resource in full.
        /// </param>
        /// <param name="title">
        /// Human-readable session title. Null until set.
        /// </param>
        /// <param name="archivedAt">
        /// When the session was archived. Null if not archived.
        /// </param>
        /// <param name="resourceArn">
        /// ARN of the session itself, not of an IAM role. It never changes. Null for a session that was created without one.
        /// </param>
        /// <param name="usage">
        /// Cumulative token usage for the session. A list returns only `input_tokens` and `output_tokens`.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsBedrockSessionListItem(
            string id,
            global::Anthropic.BetaManagedAgentsSessionStatus status,
            global::Anthropic.BetaManagedAgentsBedrockSessionListItemAgent agent,
            bool createdByMe,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsBedrockSessionListItemResource> resources,
            string? title,
            global::System.DateTime? archivedAt,
            string? resourceArn,
            global::Anthropic.BetaManagedAgentsBedrockSessionListItemUsage? usage,
            string type = "session")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Status = status;
            this.Title = title;
            this.Agent = agent ?? throw new global::System.ArgumentNullException(nameof(agent));
            this.CreatedByMe = createdByMe;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
            this.ArchivedAt = archivedAt;
            this.ResourceArn = resourceArn;
            this.Usage = usage;
            this.Resources = resources ?? throw new global::System.ArgumentNullException(nameof(resources));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsBedrockSessionListItem" /> class.
        /// </summary>
        public BetaManagedAgentsBedrockSessionListItem()
        {
        }

    }
}