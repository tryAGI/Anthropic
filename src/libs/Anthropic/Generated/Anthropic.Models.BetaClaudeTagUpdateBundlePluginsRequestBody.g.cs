
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaClaudeTagUpdateBundlePluginsRequestBody
    {
        /// <summary>
        /// The Plugins the Bundle is to hold, which replace the whole list. Each one the update adds is an identifier starting with `plugin_`, and entries the Bundle already holds can be sent back as they are. At most 200 distinct entries when the update adds one. Null or an empty list clears it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plugin_ids")]
        public global::System.Collections.Generic.IList<string>? PluginIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundlePluginsRequestBody" /> class.
        /// </summary>
        /// <param name="pluginIds">
        /// The Plugins the Bundle is to hold, which replace the whole list. Each one the update adds is an identifier starting with `plugin_`, and entries the Bundle already holds can be sent back as they are. At most 200 distinct entries when the update adds one. Null or an empty list clears it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagUpdateBundlePluginsRequestBody(
            global::System.Collections.Generic.IList<string>? pluginIds)
        {
            this.PluginIds = pluginIds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagUpdateBundlePluginsRequestBody" /> class.
        /// </summary>
        public BetaClaudeTagUpdateBundlePluginsRequestBody()
        {
        }

    }
}