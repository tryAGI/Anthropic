
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request body holds more JSON values than the limit. Each string, number, boolean, null, array and object counts, at any depth; object keys do not. Send a request with fewer values.
    /// </summary>
    public sealed partial class BetaRequestJsonValuesLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"request_json_values_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "request_json_values_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRequestJsonValuesLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRequestJsonValuesLimitExceededErrorDetails(
            string errorCode = "request_json_values_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRequestJsonValuesLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaRequestJsonValuesLimitExceededErrorDetails()
        {
        }

    }
}