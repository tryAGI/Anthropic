
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An admin of the organization has turned off MCP servers in the Console, so the request cannot use `mcp_servers`.
    /// </summary>
    public sealed partial class BetaOrganizationMcpServersDisabledErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"organization_mcp_servers_disabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "organization_mcp_servers_disabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationMcpServersDisabledErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaOrganizationMcpServersDisabledErrorDetails(
            string errorCode = "organization_mcp_servers_disabled")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationMcpServersDisabledErrorDetails" /> class.
        /// </summary>
        public BetaOrganizationMcpServersDisabledErrorDetails()
        {
        }

    }
}