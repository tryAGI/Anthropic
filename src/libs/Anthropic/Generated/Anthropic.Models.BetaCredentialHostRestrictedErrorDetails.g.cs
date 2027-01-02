
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization has a network rule that blocks requests to a host in the request or requires approval for them.
    /// </summary>
    public sealed partial class BetaCredentialHostRestrictedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_host_restricted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_host_restricted";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostRestrictedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialHostRestrictedErrorDetails(
            string errorCode = "credential_host_restricted")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostRestrictedErrorDetails" /> class.
        /// </summary>
        public BetaCredentialHostRestrictedErrorDetails()
        {
        }

    }
}