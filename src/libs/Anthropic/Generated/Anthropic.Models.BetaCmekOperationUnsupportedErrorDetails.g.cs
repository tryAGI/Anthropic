
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request is not supported for an organization that uses customer-managed encryption keys.
    /// </summary>
    public sealed partial class BetaCmekOperationUnsupportedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"cmek_operation_unsupported"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "cmek_operation_unsupported";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCmekOperationUnsupportedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCmekOperationUnsupportedErrorDetails(
            string errorCode = "cmek_operation_unsupported")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCmekOperationUnsupportedErrorDetails" /> class.
        /// </summary>
        public BetaCmekOperationUnsupportedErrorDetails()
        {
        }

    }
}