
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Stops the organization's members from asking for one directory connector. It has<br/>
    /// no ID of its own and is addressed by `directory_connector.id`.
    /// </summary>
    public sealed partial class BetaConnectorRequestBlockSchema
    {
        /// <summary>
        /// RFC 3339 datetime string: when the block was last set. Setting a block through this API when one is already present does not change it, and an owner who declines the connector with a block again in claude.ai moves it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// The blocked directory connector. When the connector directory does not show the listing to the organization, only `id` is set.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_connector")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.BetaDirectoryConnectorSchema DirectoryConnector { get; set; }

        /// <summary>
        /// Object type. Always `connector_request_block`.<br/>
        /// Default Value: connector_request_block
        /// </summary>
        /// <default>"connector_request_block"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector_request_block";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestBlockSchema" /> class.
        /// </summary>
        /// <param name="createdAt">
        /// RFC 3339 datetime string: when the block was last set. Setting a block through this API when one is already present does not change it, and an owner who declines the connector with a block again in claude.ai moves it.
        /// </param>
        /// <param name="directoryConnector">
        /// The blocked directory connector. When the connector directory does not show the listing to the organization, only `id` is set.
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector_request_block`.<br/>
        /// Default Value: connector_request_block
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestBlockSchema(
            global::System.DateTime createdAt,
            global::Anthropic.BetaDirectoryConnectorSchema directoryConnector,
            string type = "connector_request_block")
        {
            this.CreatedAt = createdAt;
            this.DirectoryConnector = directoryConnector ?? throw new global::System.ArgumentNullException(nameof(directoryConnector));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestBlockSchema" /> class.
        /// </summary>
        public BetaConnectorRequestBlockSchema()
        {
        }

    }
}