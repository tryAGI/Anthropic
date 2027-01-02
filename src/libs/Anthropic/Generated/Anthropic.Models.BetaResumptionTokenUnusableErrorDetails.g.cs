
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request could not continue from `resumption.token`. To start a new turn, remove the token and the blocks you appended, or on a Thread, create a new Thread.
    /// </summary>
    public sealed partial class BetaResumptionTokenUnusableErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"resumption_token_unusable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "resumption_token_unusable";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenUnusableErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionTokenUnusableErrorDetails(
            string errorCode = "resumption_token_unusable")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionTokenUnusableErrorDetails" /> class.
        /// </summary>
        public BetaResumptionTokenUnusableErrorDetails()
        {
        }

    }
}