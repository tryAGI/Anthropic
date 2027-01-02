
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaCreateBundleCredentialResponseError3
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"conflict_error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "conflict_error";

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
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails>))]
        public global::Anthropic.AnyOf<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails>? Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCreateBundleCredentialResponseError3" /> class.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="details"></param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaCreateBundleCredentialResponseError3(
            string message,
            global::Anthropic.AnyOf<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails>? details,
            string type = "conflict_error")
        {
            this.Type = type;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Details = details;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaCreateBundleCredentialResponseError3" /> class.
        /// </summary>
        public BetaCreateBundleCredentialResponseError3()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaCreateBundleCredentialResponseError3"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaCreateBundleCredentialResponseError3 FromMessage(string message)
        {
            return new BetaCreateBundleCredentialResponseError3
            {
                Message = message,
            };
        }

    }
}