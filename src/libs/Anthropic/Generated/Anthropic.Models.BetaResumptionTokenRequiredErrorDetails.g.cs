
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// With `resumption` enabled, only a token can continue this response. Send the token from the paused response. If it has no token, start a new turn or disable `resumption`.
    /// </summary>
    public sealed partial class BetaResumptionTokenRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"resumption_token_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "resumption_token_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionTokenRequiredErrorDetails(
            string errorCode = "resumption_token_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenRequiredErrorDetails" /> class.
        /// </summary>
        public BetaResumptionTokenRequiredErrorDetails()
        {
        }

    }
}