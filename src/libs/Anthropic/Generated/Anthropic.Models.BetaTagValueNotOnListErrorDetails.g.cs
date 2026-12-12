
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key accepts only its active listed values, or the value the project already has. Add the value to the list first; an archived value must be made active again in claude.ai's settings.
    /// </summary>
    public sealed partial class BetaTagValueNotOnListErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"tag_value_not_on_list"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "tag_value_not_on_list";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagValueNotOnListErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTagValueNotOnListErrorDetails(
            string errorCode = "tag_value_not_on_list")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTagValueNotOnListErrorDetails" /> class.
        /// </summary>
        public BetaTagValueNotOnListErrorDetails()
        {
        }

    }
}