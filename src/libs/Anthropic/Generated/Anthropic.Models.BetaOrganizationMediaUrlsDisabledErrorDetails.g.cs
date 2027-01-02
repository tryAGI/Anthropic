
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An admin of the organization has turned off URL sources in the Console, so the request cannot give an image or document by URL.
    /// </summary>
    public sealed partial class BetaOrganizationMediaUrlsDisabledErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"organization_media_urls_disabled"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "organization_media_urls_disabled";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationMediaUrlsDisabledErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaOrganizationMediaUrlsDisabledErrorDetails(
            string errorCode = "organization_media_urls_disabled")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaOrganizationMediaUrlsDisabledErrorDetails" /> class.
        /// </summary>
        public BetaOrganizationMediaUrlsDisabledErrorDetails()
        {
        }

    }
}