
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// This stop has a token.
    /// </summary>
    public sealed partial class BetaResumptionAvailable
    {
        /// <summary>
        /// Opaque token that continues the turn. Send the request again with the response's content at the end of `messages` in an `assistant` message, and `resumption` set to `{"type": "enabled", "token": "..."}`, using this value as the token.<br/>
        /// Store the token and send it back unchanged, within 24 hours. It can be far larger than the rest of the response, and its size and encoding can change.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Token { get; set; }

        /// <summary>
        /// Default Value: available
        /// </summary>
        /// <default>"available"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "available";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionAvailable" /> class.
        /// </summary>
        /// <param name="token">
        /// Opaque token that continues the turn. Send the request again with the response's content at the end of `messages` in an `assistant` message, and `resumption` set to `{"type": "enabled", "token": "..."}`, using this value as the token.<br/>
        /// Store the token and send it back unchanged, within 24 hours. It can be far larger than the rest of the response, and its size and encoding can change.
        /// </param>
        /// <param name="type">
        /// Default Value: available
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionAvailable(
            string token,
            string type = "available")
        {
            this.Token = token ?? throw new global::System.ArgumentNullException(nameof(token));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionAvailable" /> class.
        /// </summary>
        public BetaResumptionAvailable()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaResumptionAvailable"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaResumptionAvailable FromToken(string token)
        {
            return new BetaResumptionAvailable
            {
                Token = token,
            };
        }

    }
}