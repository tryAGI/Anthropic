
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tag key already has the maximum number of active values on its list. Archive values in claude.ai's settings first.
    /// </summary>
    public sealed partial class BetaTooManyListedTagValuesErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"too_many_listed_tag_values"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "too_many_listed_tag_values";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyListedTagValuesErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTooManyListedTagValuesErrorDetails(
            string errorCode = "too_many_listed_tag_values")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyListedTagValuesErrorDetails" /> class.
        /// </summary>
        public BetaTooManyListedTagValuesErrorDetails()
        {
        }

    }
}