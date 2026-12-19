
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A deleted Admin API key.
    /// </summary>
    public sealed partial class BetaDeletedApiKey
    {
        /// <summary>
        /// ID of the deleted API key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ApiKeyId { get; set; }

        /// <summary>
        /// Deleted object type. Always `"api_key_deleted"`.<br/>
        /// Default Value: api_key_deleted
        /// </summary>
        /// <default>"api_key_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "api_key_deleted";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDeletedApiKey" /> class.
        /// </summary>
        /// <param name="apiKeyId">
        /// ID of the deleted API key.
        /// </param>
        /// <param name="type">
        /// Deleted object type. Always `"api_key_deleted"`.<br/>
        /// Default Value: api_key_deleted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDeletedApiKey(
            string apiKeyId,
            string type = "api_key_deleted")
        {
            this.ApiKeyId = apiKeyId ?? throw new global::System.ArgumentNullException(nameof(apiKeyId));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDeletedApiKey" /> class.
        /// </summary>
        public BetaDeletedApiKey()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaDeletedApiKey"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaDeletedApiKey FromApiKeyId(string apiKeyId)
        {
            return new BetaDeletedApiKey
            {
                ApiKeyId = apiKeyId,
            };
        }

    }
}