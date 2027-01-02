
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Gives an agent the memory tools, through which it reads and writes the memory stores attached to its session. An entry with `type` alone enables every memory tool with `always_allow`.<br/>
    /// A thread is offered a memory tool only if its own agent's entry enables it and the session has a `memory_store` resource. A writing tool also needs a store attached `read_write`.
    /// </summary>
    public sealed partial class BetaManagedAgentsMemoryToolset20261030Params
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"memory_toolset_20261030"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "memory_toolset_20261030";

        /// <summary>
        /// Default configuration applied to all tools in this set. Defaults: `enabled` true, `permission_policy` `always_allow`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_config")]
        public global::Anthropic.BetaManagedAgentsAgentToolsetDefaultConfigParams? DefaultConfig { get; set; }

        /// <summary>
        /// Per-tool configuration overrides. Null is treated as an empty array.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configs")]
        public global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsMemoryToolConfigParams>? Configs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolset20261030Params" /> class.
        /// </summary>
        /// <param name="defaultConfig">
        /// Default configuration applied to all tools in this set. Defaults: `enabled` true, `permission_policy` `always_allow`.
        /// </param>
        /// <param name="configs">
        /// Per-tool configuration overrides. Null is treated as an empty array.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsMemoryToolset20261030Params(
            global::Anthropic.BetaManagedAgentsAgentToolsetDefaultConfigParams? defaultConfig,
            global::System.Collections.Generic.IList<global::Anthropic.BetaManagedAgentsMemoryToolConfigParams>? configs,
            string type = "memory_toolset_20261030")
        {
            this.Type = type;
            this.DefaultConfig = defaultConfig;
            this.Configs = configs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolset20261030Params" /> class.
        /// </summary>
        public BetaManagedAgentsMemoryToolset20261030Params()
        {
        }

    }
}