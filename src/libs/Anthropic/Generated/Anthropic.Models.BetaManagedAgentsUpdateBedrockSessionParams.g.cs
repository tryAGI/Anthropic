
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Request parameters for updating a `session` on Amazon Bedrock. Omit a field to preserve its current value.<br/>
    /// Example: {"title":"Claim 2291"}
    /// </summary>
    public sealed partial class BetaManagedAgentsUpdateBedrockSessionParams
    {
        /// <summary>
        /// Human-readable session title. Null leaves the title unchanged.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// Changes to the metadata. Set a key to a string to add or replace it, or to null to delete it. Omit this field to keep the metadata as it is. Do not set the whole field to null. It does not clear the metadata: the service either ignores the null or fails the request with a 400 error and saves nothing. To clear the metadata, set each key to null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public object? Metadata { get; set; }

        /// <summary>
        /// Agent configuration update. Only `tools` and `mcp_servers` are updatable mid-session. The session must not be running. Null is treated as absent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent")]
        public global::Anthropic.BetaManagedAgentsBedrockSessionAgentUpdate? Agent { get; set; }

        /// <summary>
        /// Enforced spend ceiling for the session. Set an object to replace the budget of a session that was created with one, or `null` to remove it; omit this field to keep the budget. A budget cannot be added to a session created without one, and a removed budget cannot be re-added. You can change the budget until the session is terminated. An object fails with a 400 error if its `max_list_cost` is at or below the session's consumed list cost, or if the session has used a model that has no list price. `null` skips those two checks, and changes nothing on a session that has no budget. A change restarts the work that the budget stopped, with no new event from the client. In a session that has an `s3_mount` or `s3_object` resource, restarting the work also starts the sandbox if none is running. If the sandbox does not start, the update still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. If the service does not support this field, the request fails with a 400 error that names `budget`, even with `null`, and nothing is saved. A retry does not help. To make the other changes, send the request again without this field. The session's budget then stays as it was.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budget")]
        public global::Anthropic.BetaManagedAgentsBudget? Budget { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsUpdateBedrockSessionParams" /> class.
        /// </summary>
        /// <param name="title">
        /// Human-readable session title. Null leaves the title unchanged.
        /// </param>
        /// <param name="metadata">
        /// Changes to the metadata. Set a key to a string to add or replace it, or to null to delete it. Omit this field to keep the metadata as it is. Do not set the whole field to null. It does not clear the metadata: the service either ignores the null or fails the request with a 400 error and saves nothing. To clear the metadata, set each key to null.
        /// </param>
        /// <param name="agent">
        /// Agent configuration update. Only `tools` and `mcp_servers` are updatable mid-session. The session must not be running. Null is treated as absent.
        /// </param>
        /// <param name="budget">
        /// Enforced spend ceiling for the session. Set an object to replace the budget of a session that was created with one, or `null` to remove it; omit this field to keep the budget. A budget cannot be added to a session created without one, and a removed budget cannot be re-added. You can change the budget until the session is terminated. An object fails with a 400 error if its `max_list_cost` is at or below the session's consumed list cost, or if the session has used a model that has no list price. `null` skips those two checks, and changes nothing on a session that has no budget. A change restarts the work that the budget stopped, with no new event from the client. In a session that has an `s3_mount` or `s3_object` resource, restarting the work also starts the sandbox if none is running. If the sandbox does not start, the update still succeeds. In such a session, `session.error` events report a failed mount or copy, or a `working_directory` that cannot be created, and can report other causes. If the service does not support this field, the request fails with a 400 error that names `budget`, even with `null`, and nothing is saved. A retry does not help. To make the other changes, send the request again without this field. The session's budget then stays as it was.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsUpdateBedrockSessionParams(
            string? title,
            object? metadata,
            global::Anthropic.BetaManagedAgentsBedrockSessionAgentUpdate? agent,
            global::Anthropic.BetaManagedAgentsBudget? budget)
        {
            this.Title = title;
            this.Metadata = metadata;
            this.Agent = agent;
            this.Budget = budget;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsUpdateBedrockSessionParams" /> class.
        /// </summary>
        public BetaManagedAgentsUpdateBedrockSessionParams()
        {
        }

    }
}