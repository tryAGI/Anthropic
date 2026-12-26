
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaUpdateBundleCredentialResponseError
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"invalid_request_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "invalid_request_error";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaCredentialAuthRequiredErrorDetails, global::Anthropic.BetaCredentialHostNotAllowedErrorDetails, global::Anthropic.BetaCredentialHostRestrictedErrorDetails, global::Anthropic.BetaCredentialLimitExceededErrorDetails, global::Anthropic.BetaCredentialReadOnlyErrorDetails>))]
        public global::Anthropic.AnyOf<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaCredentialAuthRequiredErrorDetails, global::Anthropic.BetaCredentialHostNotAllowedErrorDetails, global::Anthropic.BetaCredentialHostRestrictedErrorDetails, global::Anthropic.BetaCredentialLimitExceededErrorDetails, global::Anthropic.BetaCredentialReadOnlyErrorDetails>? Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUpdateBundleCredentialResponseError" /> class.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="details"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaUpdateBundleCredentialResponseError(
            string message,
            global::Anthropic.AnyOf<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaCredentialAuthRequiredErrorDetails, global::Anthropic.BetaCredentialHostNotAllowedErrorDetails, global::Anthropic.BetaCredentialHostRestrictedErrorDetails, global::Anthropic.BetaCredentialLimitExceededErrorDetails, global::Anthropic.BetaCredentialReadOnlyErrorDetails>? details,
            string type = "invalid_request_error")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Details = details;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaUpdateBundleCredentialResponseError" /> class.
        /// </summary>
        public BetaUpdateBundleCredentialResponseError()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaUpdateBundleCredentialResponseError"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaUpdateBundleCredentialResponseError FromMessage(string message)
        {
            return new BetaUpdateBundleCredentialResponseError
            {
                Message = message,
            };
        }

    }
}