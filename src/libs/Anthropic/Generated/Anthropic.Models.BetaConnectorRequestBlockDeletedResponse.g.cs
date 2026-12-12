
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BetaConnectorRequestBlockDeletedResponse
    {
        /// <summary>
        /// The directory connector whose block was removed (prefixed `mcpd_`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("directory_connector_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DirectoryConnectorId { get; set; }

        /// <summary>
        /// Object type. Always `connector_request_block_deleted`.<br/>
        /// Default Value: connector_request_block_deleted
        /// </summary>
        /// <default>"connector_request_block_deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "connector_request_block_deleted";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestBlockDeletedResponse" /> class.
        /// </summary>
        /// <param name="directoryConnectorId">
        /// The directory connector whose block was removed (prefixed `mcpd_`).
        /// </param>
        /// <param name="type">
        /// Object type. Always `connector_request_block_deleted`.<br/>
        /// Default Value: connector_request_block_deleted
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorRequestBlockDeletedResponse(
            string directoryConnectorId,
            string type = "connector_request_block_deleted")
        {
            this.DirectoryConnectorId = directoryConnectorId ?? throw new global::System.ArgumentNullException(nameof(directoryConnectorId));
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorRequestBlockDeletedResponse" /> class.
        /// </summary>
        public BetaConnectorRequestBlockDeletedResponse()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaConnectorRequestBlockDeletedResponse"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaConnectorRequestBlockDeletedResponse FromDirectoryConnectorId(string directoryConnectorId)
        {
            return new BetaConnectorRequestBlockDeletedResponse
            {
                DirectoryConnectorId = directoryConnectorId,
            };
        }

    }
}