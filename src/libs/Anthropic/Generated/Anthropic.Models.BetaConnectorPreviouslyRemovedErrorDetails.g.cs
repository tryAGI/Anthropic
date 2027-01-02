
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The organization enabled this connector earlier and has since removed it, and only an owner in claude.ai can enable it again, which approves the Connector Request.
    /// </summary>
    public sealed partial class BetaConnectorPreviouslyRemovedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"connector_previously_removed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "connector_previously_removed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorPreviouslyRemovedErrorDetails" /> class.
        /// </summary>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaConnectorPreviouslyRemovedErrorDetails(
            string errorCode = "connector_previously_removed")
        {
            this.ErrorCode = errorCode;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaConnectorPreviouslyRemovedErrorDetails" /> class.
        /// </summary>
        public BetaConnectorPreviouslyRemovedErrorDetails()
        {
        }

    }
}