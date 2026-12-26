
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The agent can keep working while its tool calls run.
    /// </summary>
    public sealed partial class BetaManagedAgentsSessionAsyncToolsEnabledParams
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"enabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "enabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSessionAsyncToolsEnabledParams" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsSessionAsyncToolsEnabledParams(
            string type = "enabled")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsSessionAsyncToolsEnabledParams" /> class.
        /// </summary>
        public BetaManagedAgentsSessionAsyncToolsEnabledParams()
        {
        }

    }
}