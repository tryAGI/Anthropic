
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The model's output didn't match your schema.
    /// </summary>
    public sealed partial class BetaSchemaEnforcementFailedStopDetails
    {
        /// <summary>
        /// Default Value: schema_enforcement_failed
        /// </summary>
        /// <default>"schema_enforcement_failed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "schema_enforcement_failed";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSchemaEnforcementFailedStopDetails" /> class.
        /// </summary>
        /// <param name="type">
        /// Default Value: schema_enforcement_failed
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaSchemaEnforcementFailedStopDetails(
            string type = "schema_enforcement_failed")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaSchemaEnforcementFailedStopDetails" /> class.
        /// </summary>
        public BetaSchemaEnforcementFailedStopDetails()
        {
        }

    }
}