
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key accepts any value and has reached its limit of different values that are not on its list. Use a value it has had before, use another tag key, or have an owner switch it to a list in claude.ai's settings and add the value to the list.
    /// </summary>
    public sealed partial class BetaTooManyUnlistedTagValuesErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"too_many_unlisted_tag_values"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "too_many_unlisted_tag_values";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyUnlistedTagValuesErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTooManyUnlistedTagValuesErrorDetails(
            string errorCode = "too_many_unlisted_tag_values")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyUnlistedTagValuesErrorDetails" /> class.
        /// </summary>
        public BetaTooManyUnlistedTagValuesErrorDetails()
        {
        }

    }
}