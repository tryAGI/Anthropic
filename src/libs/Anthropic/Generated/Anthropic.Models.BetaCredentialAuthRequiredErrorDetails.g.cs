
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The update lets the credential match a request that it did not match before, or changes a setting in `auth`, and leaves the secret out.
    /// </summary>
    public sealed partial class BetaCredentialAuthRequiredErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_auth_required"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_auth_required";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialAuthRequiredErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialAuthRequiredErrorDetails(
            string errorCode = "credential_auth_required")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialAuthRequiredErrorDetails" /> class.
        /// </summary>
        public BetaCredentialAuthRequiredErrorDetails()
        {
        }

    }
}