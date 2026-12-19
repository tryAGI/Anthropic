
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The connector cannot be enabled for the organization, through this API or in claude.ai: for example, the connector directory no longer lists it or does not offer it to the organization. Deny the Connector Request so that the members waiting on it are answered.
    /// </summary>
    public sealed partial class BetaConnectorUnavailableErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"connector_unavailable"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "connector_unavailable";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorUnavailableErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorUnavailableErrorDetails(
            string errorCode = "connector_unavailable")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorUnavailableErrorDetails" /> class.
        /// </summary>
        public BetaConnectorUnavailableErrorDetails()
        {
        }

    }
}