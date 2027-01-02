
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The most that members may allow for one tool, set by an owner. The `*` entry<br/>
    /// applies to tools without their own entry.
    /// </summary>
    public sealed partial class BetaConnectorToolPolicySchema
    {
        /// <summary>
        /// The most a member may choose for the tool: `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_permission")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaConnectorToolPolicySchemaMaxPermissionJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaConnectorToolPolicySchemaMaxPermission MaxPermission { get; set; }

        /// <summary>
        /// The tool's name, or `*` for the connector-wide default.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorToolPolicySchema" /> class.
        /// </summary>
        /// <param name="maxPermission">
        /// The most a member may choose for the tool: `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
        /// </param>
        /// <param name="toolName">
        /// The tool's name, or `*` for the connector-wide default.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorToolPolicySchema(
            global::Anthropic.BetaConnectorToolPolicySchemaMaxPermission maxPermission,
            string toolName)
        {
            this.MaxPermission = maxPermission;
            this.ToolName = toolName ?? throw new global::System.ArgumentNullException(nameof(toolName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorToolPolicySchema" /> class.
        /// </summary>
        public BetaConnectorToolPolicySchema()
        {
        }

    }
}