
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `allowed_hosts` covers a host that a read-only credential of the Bundle also covers.
    /// </summary>
    public sealed partial class BetaCredentialHostInUseErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_host_in_use"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_host_in_use";

        /// <summary>
        /// That credential's identifier, starting with `apc_`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credential_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CredentialId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostInUseErrorDetails" /> class.
        /// </summary>
        /// <param name="credentialId">
        /// That credential's identifier, starting with `apc_`.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialHostInUseErrorDetails(
            string credentialId,
            string errorCode = "credential_host_in_use")
        {
            this.ErrorCode = errorCode;
            this.CredentialId = credentialId ?? throw new global::System.ArgumentNullException(nameof(credentialId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialHostInUseErrorDetails" /> class.
        /// </summary>
        public BetaCredentialHostInUseErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaCredentialHostInUseErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaCredentialHostInUseErrorDetails FromCredentialId(string credentialId)
        {
            return new BetaCredentialHostInUseErrorDetails
            {
                CredentialId = credentialId,
            };
        }

    }
}