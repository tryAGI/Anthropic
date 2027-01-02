
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Another credential of the Bundle has the same `allowed_hosts` and `path_prefixes`.
    /// </summary>
    public sealed partial class BetaCredentialAlreadyExistsErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"credential_already_exists"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "credential_already_exists";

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
        /// Initializes a new instance of the <see cref="BetaCredentialAlreadyExistsErrorDetails" /> class.
        /// </summary>
        /// <param name="credentialId">
        /// That credential's identifier, starting with `apc_`.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCredentialAlreadyExistsErrorDetails(
            string credentialId,
            string errorCode = "credential_already_exists")
        {
            this.ErrorCode = errorCode;
            this.CredentialId = credentialId ?? throw new global::System.ArgumentNullException(nameof(credentialId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCredentialAlreadyExistsErrorDetails" /> class.
        /// </summary>
        public BetaCredentialAlreadyExistsErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaCredentialAlreadyExistsErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaCredentialAlreadyExistsErrorDetails FromCredentialId(string credentialId)
        {
            return new BetaCredentialAlreadyExistsErrorDetails
            {
                CredentialId = credentialId,
            };
        }

    }
}