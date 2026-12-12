
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// There are more connector requests than this endpoint can read in one call, and retrying will not help. The message says which filter, if any, narrows the call.
    /// </summary>
    public sealed partial class BetaTooManyConnectorRequestsErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"too_many_connector_requests"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "too_many_connector_requests";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyConnectorRequestsErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTooManyConnectorRequestsErrorDetails(
            string errorCode = "too_many_connector_requests")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyConnectorRequestsErrorDetails" /> class.
        /// </summary>
        public BetaTooManyConnectorRequestsErrorDetails()
        {
        }

    }
}