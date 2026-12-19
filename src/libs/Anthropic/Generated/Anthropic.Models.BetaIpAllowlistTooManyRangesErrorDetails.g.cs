
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The list would grow past the most ranges it can hold.
    /// </summary>
    public sealed partial class BetaIpAllowlistTooManyRangesErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"ip_allowlist_too_many_ranges"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "ip_allowlist_too_many_ranges";

        /// <summary>
        /// The most ranges the list can hold.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_ranges")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxRanges { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistTooManyRangesErrorDetails" /> class.
        /// </summary>
        /// <param name="maxRanges">
        /// The most ranges the list can hold.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaIpAllowlistTooManyRangesErrorDetails(
            int maxRanges,
            string errorCode = "ip_allowlist_too_many_ranges")
        {
            this.ErrorCode = errorCode;
            this.MaxRanges = maxRanges;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaIpAllowlistTooManyRangesErrorDetails" /> class.
        /// </summary>
        public BetaIpAllowlistTooManyRangesErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaIpAllowlistTooManyRangesErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaIpAllowlistTooManyRangesErrorDetails FromMaxRanges(int maxRanges)
        {
            return new BetaIpAllowlistTooManyRangesErrorDetails
            {
                MaxRanges = maxRanges,
            };
        }

    }
}