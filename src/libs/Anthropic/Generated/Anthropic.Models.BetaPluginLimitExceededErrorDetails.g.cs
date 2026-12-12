
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The update adds an entry, and the list would hold more distinct entries than the limit.
    /// </summary>
    public sealed partial class BetaPluginLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"plugin_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "plugin_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPluginLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaPluginLimitExceededErrorDetails(
            string errorCode = "plugin_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaPluginLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaPluginLimitExceededErrorDetails()
        {
        }

    }
}