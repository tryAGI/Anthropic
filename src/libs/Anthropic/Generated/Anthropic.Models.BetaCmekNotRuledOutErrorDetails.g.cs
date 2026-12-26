
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request is not supported for an organization that may use customer-managed encryption keys.
    /// </summary>
    public sealed partial class BetaCmekNotRuledOutErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"cmek_not_ruled_out"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "cmek_not_ruled_out";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCmekNotRuledOutErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCmekNotRuledOutErrorDetails(
            string errorCode = "cmek_not_ruled_out")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCmekNotRuledOutErrorDetails" /> class.
        /// </summary>
        public BetaCmekNotRuledOutErrorDetails()
        {
        }

    }
}