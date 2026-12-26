
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Admin API key that acted, identified by its ID.
    /// </summary>
    public sealed partial class BetaApiActorSchema
    {
        /// <summary>
        /// Tagged ID of the API key (`apikey_` prefix).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_key_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ApiKeyId { get; set; }

        /// <summary>
        /// Actor type. Always `api_actor`.<br/>
        /// Default Value: api_actor
        /// </summary>
        /// <default>"api_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "api_actor";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApiActorSchema" /> class.
        /// </summary>
        /// <param name="apiKeyId">
        /// Tagged ID of the API key (`apikey_` prefix).
        /// </param>
        /// <param name="type">
        /// Actor type. Always `api_actor`.<br/>
        /// Default Value: api_actor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaApiActorSchema(
            string apiKeyId,
            string type = "api_actor")
        {
            this.ApiKeyId = apiKeyId ?? throw new global::System.ArgumentNullException(nameof(apiKeyId));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaApiActorSchema" /> class.
        /// </summary>
        public BetaApiActorSchema()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaApiActorSchema"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaApiActorSchema FromApiKeyId(string apiKeyId)
        {
            return new BetaApiActorSchema
            {
                ApiKeyId = apiKeyId,
            };
        }

    }
}