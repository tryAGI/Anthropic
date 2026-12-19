
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Anthropic has turned off URL image and document sources, the `web_fetch` tool and `mcp_servers` for the organization, so the request cannot use them.
    /// </summary>
    public sealed partial class BetaOrganizationUrlFetchDisabledErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"organization_url_fetch_disabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "organization_url_fetch_disabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationUrlFetchDisabledErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaOrganizationUrlFetchDisabledErrorDetails(
            string errorCode = "organization_url_fetch_disabled")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationUrlFetchDisabledErrorDetails" /> class.
        /// </summary>
        public BetaOrganizationUrlFetchDisabledErrorDetails()
        {
        }

    }
}