
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization must accept legal terms each time it enables a connector, which only a signed-in owner can do, so the connector cannot be enabled through this API. An owner who enables it in claude.ai approves the Connector Request.
    /// </summary>
    public sealed partial class BetaLegalAttestationRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"legal_attestation_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "legal_attestation_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLegalAttestationRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaLegalAttestationRequiredErrorDetails(
            string errorCode = "legal_attestation_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaLegalAttestationRequiredErrorDetails" /> class.
        /// </summary>
        public BetaLegalAttestationRequiredErrorDetails()
        {
        }

    }
}