
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request's JSON schemas can't be compiled now, usually because the organization reached its schema compilation limit. Retry after the time in the `retry-after` header.
    /// </summary>
    public sealed partial class BetaSchemaCompilationRateLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"schema_compilation_rate_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "schema_compilation_rate_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSchemaCompilationRateLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSchemaCompilationRateLimitExceededErrorDetails(
            string errorCode = "schema_compilation_rate_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSchemaCompilationRateLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaSchemaCompilationRateLimitExceededErrorDetails()
        {
        }

    }
}