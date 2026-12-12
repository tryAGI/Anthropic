
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A connector's listing in the connector directory, embedded to identify a<br/>
    /// Connector Request, a Connector Request Block or the listing a Connector was added<br/>
    /// from. Not a resource of this API.
    /// </summary>
    public sealed partial class BetaDirectoryConnectorSchema
    {
        /// <summary>
        /// The listing's one-line description; null when the listing gives none, or once delisted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// The listing's page in the connector directory on claude.ai; null when the listing has no page yet, or once delisted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_url")]
        public string? DirectoryUrl { get; set; }

        /// <summary>
        /// Tagged ID of the directory listing (`mcpd_` prefix). The same for every organization; distinct from the `mcpsrv_` ID an organization's enabled connector has.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The listing's display name as members see it; when the directory no longer lists the connector, the name it last gave it, or null.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Object type. Always `directory_connector`.<br/>
        /// Default Value: directory_connector
        /// </summary>
        /// <default>"directory_connector"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "directory_connector";

        /// <summary>
        /// The origin (scheme://host[:port]) of the server's URL, never its path or query; null when the listing has no fixed URL (none, or one chosen at enable time), or once delisted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDirectoryConnectorSchema" /> class.
        /// </summary>
        /// <param name="id">
        /// Tagged ID of the directory listing (`mcpd_` prefix). The same for every organization; distinct from the `mcpsrv_` ID an organization's enabled connector has.
        /// </param>
        /// <param name="description">
        /// The listing's one-line description; null when the listing gives none, or once delisted.
        /// </param>
        /// <param name="directoryUrl">
        /// The listing's page in the connector directory on claude.ai; null when the listing has no page yet, or once delisted.
        /// </param>
        /// <param name="name">
        /// The listing's display name as members see it; when the directory no longer lists the connector, the name it last gave it, or null.
        /// </param>
        /// <param name="url">
        /// The origin (scheme://host[:port]) of the server's URL, never its path or query; null when the listing has no fixed URL (none, or one chosen at enable time), or once delisted.
        /// </param>
        /// <param name="type">
        /// Object type. Always `directory_connector`.<br/>
        /// Default Value: directory_connector
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDirectoryConnectorSchema(
            string id,
            string? description,
            string? directoryUrl,
            string? name,
            string? url,
            string type = "directory_connector")
        {
            this.Description = description;
            this.DirectoryUrl = directoryUrl;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name;
            this.Type = type;
            this.Url = url;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDirectoryConnectorSchema" /> class.
        /// </summary>
        public BetaDirectoryConnectorSchema()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaDirectoryConnectorSchema"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaDirectoryConnectorSchema FromId(string id)
        {
            return new BetaDirectoryConnectorSchema
            {
                Id = id,
            };
        }

    }
}