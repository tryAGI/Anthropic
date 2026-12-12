
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key accepts any value, so this API does not list its values or add values to it. An owner can switch it to a list in claude.ai's settings.
    /// </summary>
    public sealed partial class BetaTagKeyNotListErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"tag_key_not_list"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "tag_key_not_list";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagKeyNotListErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTagKeyNotListErrorDetails(
            string errorCode = "tag_key_not_list")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagKeyNotListErrorDetails" /> class.
        /// </summary>
        public BetaTagKeyNotListErrorDetails()
        {
        }

    }
}