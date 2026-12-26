
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The credential is read-only: it is changed in claude.ai.
    /// </summary>
    public sealed partial class BetaCredentialReadOnlyErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_read_only"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_read_only";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialReadOnlyErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialReadOnlyErrorDetails(
            string errorCode = "credential_read_only")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialReadOnlyErrorDetails" /> class.
        /// </summary>
        public BetaCredentialReadOnlyErrorDetails()
        {
        }

    }
}