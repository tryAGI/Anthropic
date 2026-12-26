
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The Bundle Domain is read-only.
    /// </summary>
    public sealed partial class BetaDomainReadOnlyErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"domain_read_only"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "domain_read_only";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainReadOnlyErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaDomainReadOnlyErrorDetails(
            string errorCode = "domain_read_only")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaDomainReadOnlyErrorDetails" /> class.
        /// </summary>
        public BetaDomainReadOnlyErrorDetails()
        {
        }

    }
}