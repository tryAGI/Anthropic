
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The version in `plugin_version_id` did not pass its content scan, so it cannot be served.
    /// </summary>
    public sealed partial class ScanFailedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"scan_failed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "scan_failed";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("plugin_version_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string PluginVersionId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ScanFailedErrorDetails" /> class.
        /// </summary>
        /// <param name="pluginVersionId"></param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ScanFailedErrorDetails(
            string pluginVersionId,
            string errorCode = "scan_failed")
        {
            this.ErrorCode = errorCode;
            this.PluginVersionId = pluginVersionId ?? throw new global::System.ArgumentNullException(nameof(pluginVersionId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ScanFailedErrorDetails" /> class.
        /// </summary>
        public ScanFailedErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="ScanFailedErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static ScanFailedErrorDetails FromPluginVersionId(string pluginVersionId)
        {
            return new ScanFailedErrorDetails
            {
                PluginVersionId = pluginVersionId,
            };
        }

    }
}