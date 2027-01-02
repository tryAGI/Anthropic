
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The update adds an entry, and the request or the Bundle would hold more than the limit.
    /// </summary>
    public sealed partial class BetaRepositoryLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"repository_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "repository_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaRepositoryLimitExceededErrorDetails(
            string errorCode = "repository_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaRepositoryLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaRepositoryLimitExceededErrorDetails()
        {
        }

    }
}