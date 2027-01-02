
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Configuration override for a specific memory tool.
    /// </summary>
    public sealed partial class BetaManagedAgentsMemoryToolConfigParams
    {
        /// <summary>
        /// The memory tool this entry configures. At most one entry per tool.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsMemoryToolNameJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaManagedAgentsMemoryToolName Name { get; set; }

        /// <summary>
        /// Optional. Must equal `name`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.BetaManagedAgentsMemoryToolNameJsonConverter))]
        public global::Anthropic.BetaManagedAgentsMemoryToolName? Type { get; set; }

        /// <summary>
        /// Whether this tool is enabled and available to Claude. Overrides the default_config setting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// Permission policy for this tool. Overrides the default_config setting.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("permission_policy")]
        public global::Anthropic.BetaManagedAgentsPermissionPolicy? PermissionPolicy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolConfigParams" /> class.
        /// </summary>
        /// <param name="name">
        /// The memory tool this entry configures. At most one entry per tool.
        /// </param>
        /// <param name="type">
        /// Optional. Must equal `name`.
        /// </param>
        /// <param name="enabled">
        /// Whether this tool is enabled and available to Claude. Overrides the default_config setting.
        /// </param>
        /// <param name="permissionPolicy">
        /// Permission policy for this tool. Overrides the default_config setting.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaManagedAgentsMemoryToolConfigParams(
            global::Anthropic.BetaManagedAgentsMemoryToolName name,
            global::Anthropic.BetaManagedAgentsMemoryToolName? type,
            bool? enabled,
            global::Anthropic.BetaManagedAgentsPermissionPolicy? permissionPolicy)
        {
            this.Name = name;
            this.Type = type;
            this.Enabled = enabled;
            this.PermissionPolicy = permissionPolicy;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaManagedAgentsMemoryToolConfigParams" /> class.
        /// </summary>
        public BetaManagedAgentsMemoryToolConfigParams()
        {
        }

    }
}