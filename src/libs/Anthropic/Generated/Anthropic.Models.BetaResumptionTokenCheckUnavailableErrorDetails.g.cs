
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The server cannot check `resumption.token`, for a temporary reason. The token stays usable. Send the same request again.
    /// </summary>
    public sealed partial class BetaResumptionTokenCheckUnavailableErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"resumption_token_check_unavailable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "resumption_token_check_unavailable";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenCheckUnavailableErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionTokenCheckUnavailableErrorDetails(
            string errorCode = "resumption_token_check_unavailable")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenCheckUnavailableErrorDetails" /> class.
        /// </summary>
        public BetaResumptionTokenCheckUnavailableErrorDetails()
        {
        }

    }
}