
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `resumption.token` is malformed or was not issued by Anthropic. Send the token from the paused response, unchanged.
    /// </summary>
    public sealed partial class BetaResumptionTokenInvalidErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"resumption_token_invalid"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "resumption_token_invalid";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenInvalidErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionTokenInvalidErrorDetails(
            string errorCode = "resumption_token_invalid")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenInvalidErrorDetails" /> class.
        /// </summary>
        public BetaResumptionTokenInvalidErrorDetails()
        {
        }

    }
}