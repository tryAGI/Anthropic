
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The request includes a host that no credential may reach.
    /// </summary>
    public sealed partial class BetaCredentialHostNotAllowedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_host_not_allowed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_host_not_allowed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostNotAllowedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialHostNotAllowedErrorDetails(
            string errorCode = "credential_host_not_allowed")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostNotAllowedErrorDetails" /> class.
        /// </summary>
        public BetaCredentialHostNotAllowedErrorDetails()
        {
        }

    }
}