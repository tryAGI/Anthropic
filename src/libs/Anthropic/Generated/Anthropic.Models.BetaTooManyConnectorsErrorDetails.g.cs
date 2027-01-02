
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization has more connectors than this endpoint can list or, with the `enabled` filter, more connector tool restrictions than it can filter by, and retrying will not help. The message says whether listing without `enabled` will.
    /// </summary>
    public sealed partial class BetaTooManyConnectorsErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"too_many_connectors"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "too_many_connectors";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyConnectorsErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaTooManyConnectorsErrorDetails(
            string errorCode = "too_many_connectors")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaTooManyConnectorsErrorDetails" /> class.
        /// </summary>
        public BetaTooManyConnectorsErrorDetails()
        {
        }

    }
}