
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Connector Request is already approved and no member is waiting on it, so it cannot be denied. Set a Connector Request Block if members should not be able to ask for the connector again.
    /// </summary>
    public sealed partial class BetaConnectorRequestApprovedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"connector_request_approved"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "connector_request_approved";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestApprovedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestApprovedErrorDetails(
            string errorCode = "connector_request_approved")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestApprovedErrorDetails" /> class.
        /// </summary>
        public BetaConnectorRequestApprovedErrorDetails()
        {
        }

    }
}