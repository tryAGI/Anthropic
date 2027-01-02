
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The session's full metadata after the update, when this field has entries. If the field is absent or `{}`, the metadata did not change or was cleared. To get the metadata, read the session.
    /// </summary>
    public sealed partial class BetaManagedAgentsBedrockSessionUpdatedEventMetadata
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}