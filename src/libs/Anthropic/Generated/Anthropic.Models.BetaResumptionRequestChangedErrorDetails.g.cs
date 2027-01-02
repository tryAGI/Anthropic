
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request differs from the paused request in a field that it must keep, or the blocks you appended are not the complete blocks returned before the pause. The message names the first field that differs. Send the same value, or the complete blocks.
    /// </summary>
    public sealed partial class BetaResumptionRequestChangedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"resumption_request_changed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "resumption_request_changed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionRequestChangedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionRequestChangedErrorDetails(
            string errorCode = "resumption_request_changed")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionRequestChangedErrorDetails" /> class.
        /// </summary>
        public BetaResumptionRequestChangedErrorDetails()
        {
        }

    }
}