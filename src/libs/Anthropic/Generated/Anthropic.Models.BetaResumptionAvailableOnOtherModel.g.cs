
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// This refusal has a token for another model.
    /// </summary>
    public sealed partial class BetaResumptionAvailableOnOtherModel
    {
        /// <summary>
        /// Opaque token that lets another model take over the turn. Send the request again with `model` set to a permitted fallback target of the model that refused, without `fallbacks`, and with `resumption` set to `{"type": "enabled", "token": "..."}`, using this value as the token. To continue the turn, end `messages` in all of the complete blocks of the turn. To start again, send none of them. The token expires 5 minutes after the refusal.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Token { get; set; }

        /// <summary>
        /// Default Value: available_on_other_model
        /// </summary>
        /// <default>"available_on_other_model"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "available_on_other_model";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionAvailableOnOtherModel" /> class.
        /// </summary>
        /// <param name="token">
        /// Opaque token that lets another model take over the turn. Send the request again with `model` set to a permitted fallback target of the model that refused, without `fallbacks`, and with `resumption` set to `{"type": "enabled", "token": "..."}`, using this value as the token. To continue the turn, end `messages` in all of the complete blocks of the turn. To start again, send none of them. The token expires 5 minutes after the refusal.
        /// </param>
        /// <param name="type">
        /// Default Value: available_on_other_model
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaResumptionAvailableOnOtherModel(
            string token,
            string type = "available_on_other_model")
        {
            this.Token = token ?? throw new global::System.ArgumentNullException(nameof(token));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaResumptionAvailableOnOtherModel" /> class.
        /// </summary>
        public BetaResumptionAvailableOnOtherModel()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaResumptionAvailableOnOtherModel"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaResumptionAvailableOnOtherModel FromToken(string token)
        {
            return new BetaResumptionAvailableOnOtherModel
            {
                Token = token,
            };
        }

    }
}