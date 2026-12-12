
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Connector Request was denied and no member is waiting on it, so it cannot be approved. Enable the connector in claude.ai's settings, or remove any Connector Request Block and approve after a member asks again.
    /// </summary>
    public sealed partial class BetaConnectorRequestDeniedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"connector_request_denied"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "connector_request_denied";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestDeniedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestDeniedErrorDetails(
            string errorCode = "connector_request_denied")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestDeniedErrorDetails" /> class.
        /// </summary>
        public BetaConnectorRequestDeniedErrorDetails()
        {
        }

    }
}