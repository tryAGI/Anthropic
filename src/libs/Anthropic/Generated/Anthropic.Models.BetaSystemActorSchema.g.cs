
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An automated Anthropic process, acting without a member or an API key.
    /// </summary>
    public sealed partial class BetaSystemActorSchema
    {
        /// <summary>
        /// Which Anthropic process acted: `default-connectors`, which adds an organization's default connectors, or `connector-migration`, which turned the organization's earlier Google integrations (Gmail, Google Calendar, Google Drive) into connectors. Always set on a Connector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("service")]
        public string? Service { get; set; }

        /// <summary>
        /// Actor type. Always `system_actor`.<br/>
        /// Default Value: system_actor
        /// </summary>
        /// <default>"system_actor"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "system_actor";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSystemActorSchema" /> class.
        /// </summary>
        /// <param name="service">
        /// Which Anthropic process acted: `default-connectors`, which adds an organization's default connectors, or `connector-migration`, which turned the organization's earlier Google integrations (Gmail, Google Calendar, Google Drive) into connectors. Always set on a Connector.
        /// </param>
        /// <param name="type">
        /// Actor type. Always `system_actor`.<br/>
        /// Default Value: system_actor
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSystemActorSchema(
            string? service,
            string type = "system_actor")
        {
            this.Service = service;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSystemActorSchema" /> class.
        /// </summary>
        public BetaSystemActorSchema()
        {
        }

    }
}