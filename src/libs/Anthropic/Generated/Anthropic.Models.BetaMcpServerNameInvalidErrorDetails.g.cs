
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The model does not accept the name of an MCP server that the request names, in `mcp_servers` or in an `mcp_tool_use` block. Rename the server everywhere the request names it, then retry.
    /// </summary>
    public sealed partial class BetaMcpServerNameInvalidErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"mcp_server_name_invalid"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "mcp_server_name_invalid";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMcpServerNameInvalidErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaMcpServerNameInvalidErrorDetails(
            string errorCode = "mcp_server_name_invalid")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaMcpServerNameInvalidErrorDetails" /> class.
        /// </summary>
        public BetaMcpServerNameInvalidErrorDetails()
        {
        }

    }
}