
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The connector was enabled and the Connector Request approved, but its Connector Request Block could not be removed. Repeat the request, or delete the block, to finish.
    /// </summary>
    public sealed partial class BetaBlockNotRemovedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"block_not_removed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "block_not_removed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBlockNotRemovedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaBlockNotRemovedErrorDetails(
            string errorCode = "block_not_removed")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaBlockNotRemovedErrorDetails" /> class.
        /// </summary>
        public BetaBlockNotRemovedErrorDetails()
        {
        }

    }
}