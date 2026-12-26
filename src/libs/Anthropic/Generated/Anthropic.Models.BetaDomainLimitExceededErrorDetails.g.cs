
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Bundle holds as many Bundle Domains as it can. Only a create returns this.
    /// </summary>
    public sealed partial class BetaDomainLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"domain_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "domain_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDomainLimitExceededErrorDetails(
            string errorCode = "domain_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaDomainLimitExceededErrorDetails()
        {
        }

    }
}