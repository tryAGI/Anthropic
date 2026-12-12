
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A tag value is not a string of 1 to 256 characters with no leading or trailing whitespace, no `anthropic:` prefix in any letter case, and no control, line-break, invisible or blank-looking characters. A project's tags also take `null`, which removes a key's value.
    /// </summary>
    public sealed partial class BetaInvalidTagValueErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"invalid_tag_value"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "invalid_tag_value";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInvalidTagValueErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaInvalidTagValueErrorDetails(
            string errorCode = "invalid_tag_value")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaInvalidTagValueErrorDetails" /> class.
        /// </summary>
        public BetaInvalidTagValueErrorDetails()
        {
        }

    }
}