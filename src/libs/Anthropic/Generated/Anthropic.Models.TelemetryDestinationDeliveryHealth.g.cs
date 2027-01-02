
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The most recent delivery results that the API records for a telemetry destination.<br/>
    /// Changes to the destination's configuration or state don't reset these fields. Changes to these fields don't change `updated_at`. The values can lag behind the latest deliveries.<br/>
    /// See the [OpenTelemetry export guide](https://platform.claude.com/docs/en/manage-claude/opentelemetry/api#delivery-and-health) to learn how the API delivers spans and when it disables a destination.
    /// </summary>
    public sealed partial class TelemetryDestinationDeliveryHealth
    {
        /// <summary>
        /// The most recent results of the deliveries of spans to this destination.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("traces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Anthropic.TelemetryDestinationSignalDeliveryHealth Traces { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryDestinationDeliveryHealth" /> class.
        /// </summary>
        /// <param name="traces">
        /// The most recent results of the deliveries of spans to this destination.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public TelemetryDestinationDeliveryHealth(
            global::Anthropic.TelemetryDestinationSignalDeliveryHealth traces)
        {
            this.Traces = traces ?? throw new global::System.ArgumentNullException(nameof(traces));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TelemetryDestinationDeliveryHealth" /> class.
        /// </summary>
        public TelemetryDestinationDeliveryHealth()
        {
        }

    }
}