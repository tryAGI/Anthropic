
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The update adds a Plugin that is not available to the organization.
    /// </summary>
    public sealed partial class BetaPluginNotAvailableErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"plugin_not_available"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "plugin_not_available";

        /// <summary>
        /// Each identifier of the request that names no Plugin available to the organization, in the order sent.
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
        /// Initializes a new instance of the <see cref="BetaPluginNotAvailableErrorDetails" /> class.
        /// </summary>
        /// <param name="pluginIds">
        /// Each identifier of the request that names no Plugin available to the organization, in the order sent.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPluginNotAvailableErrorDetails(
            global::System.Collections.Generic.IList<string> pluginIds,
            string errorCode = "plugin_not_available")
        {
            this.ErrorCode = errorCode;
            this.PluginIds = pluginIds ?? throw new global::System.ArgumentNullException(nameof(pluginIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPluginNotAvailableErrorDetails" /> class.
        /// </summary>
        public BetaPluginNotAvailableErrorDetails()
        {
        }

    }
}