
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The memory toolset of an agent, with every default filled in.
    /// </summary>
    public sealed partial class BetaManagedAgentsMemoryToolset20261030
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_toolset_20261030"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_toolset_20261030";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_config")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsAgentToolsetDefaultConfig DefaultConfig { get; set; }

        /// <summary>
        /// The entries the request sent, in its order. Empty if it sent none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsMemoryToolConfig> Configs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolset20261030" /> class.
        /// </summary>
        /// <param name="defaultConfig"></param>
        /// <param name="configs">
        /// The entries the request sent, in its order. Empty if it sent none.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsMemoryToolset20261030(
            global::Anthropic.BetaManagedAgentsAgentToolsetDefaultConfig defaultConfig,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsMemoryToolConfig> configs,
            string type = "memory_toolset_20261030")
        {
            this.Type = type;
            this.DefaultConfig = defaultConfig ?? throw new global::System.ArgumentNullException(nameof(defaultConfig));
            this.Configs = configs ?? throw new global::System.ArgumentNullException(nameof(configs));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolset20261030" /> class.
        /// </summary>
        public BetaManagedAgentsMemoryToolset20261030()
        {
        }

    }
}