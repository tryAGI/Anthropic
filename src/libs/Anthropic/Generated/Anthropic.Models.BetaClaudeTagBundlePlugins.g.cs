
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Plugins a Bundle holds, which load in the sessions that can use the Bundle.<br/>
    /// Example: {"type":"bundle_plugins","bundle_id":"capp_011CZkZjLP1cWxj5EtMmdgbq","plugin_ids":["plugin_01JyHfbRkZvD1gW7oTqXc3Ne"]}
    /// </summary>
    public sealed partial class BetaClaudeTagBundlePlugins
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"bundle_plugins"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "bundle_plugins";

        /// <summary>
        /// The Bundle's identifier. Starts with `capp_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("bundle_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string BundleId { get; set; }

        /// <summary>
        /// The Plugins' identifiers, in the order the Bundle holds them. Each starts with `plugin_`, except that an entry added in claude.ai can have another form. Empty when it holds none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plugin_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PluginIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundlePlugins" /> class.
        /// </summary>
        /// <param name="bundleId">
        /// The Bundle's identifier. Starts with `capp_`.
        /// </param>
        /// <param name="pluginIds">
        /// The Plugins' identifiers, in the order the Bundle holds them. Each starts with `plugin_`, except that an entry added in claude.ai can have another form. Empty when it holds none.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaClaudeTagBundlePlugins(
            string bundleId,
            global::System.Collections.Generic.IList<string> pluginIds,
            string type = "bundle_plugins")
        {
            this.Type = type;
            this.BundleId = bundleId ?? throw new global::System.ArgumentNullException(nameof(bundleId));
            this.PluginIds = pluginIds ?? throw new global::System.ArgumentNullException(nameof(pluginIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaClaudeTagBundlePlugins" /> class.
        /// </summary>
        public BetaClaudeTagBundlePlugins()
        {
        }

    }
}