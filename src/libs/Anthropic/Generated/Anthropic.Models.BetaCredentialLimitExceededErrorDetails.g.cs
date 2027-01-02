
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Bundle holds as many credentials as it can. Only a create returns this.
    /// </summary>
    public sealed partial class BetaCredentialLimitExceededErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_limit_exceeded"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_limit_exceeded";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialLimitExceededErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialLimitExceededErrorDetails(
            string errorCode = "credential_limit_exceeded")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialLimitExceededErrorDetails" /> class.
        /// </summary>
        public BetaCredentialLimitExceededErrorDetails()
        {
        }

    }
}