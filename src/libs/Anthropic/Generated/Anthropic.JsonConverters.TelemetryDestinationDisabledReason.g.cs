#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class TelemetryDestinationDisabledReasonJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.TelemetryDestinationDisabledReason>
    {
        /// <inheritdoc />
        public override global::Anthropic.TelemetryDestinationDisabledReason Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationDisabledReasonDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.TelemetryDestinationDisabledReasonCaller? caller = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType.Caller)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonCaller), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonCaller> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationDisabledReasonCaller)}");
                caller = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure? sustainedFailure = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType.SustainedFailure)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure)}");
                sustainedFailure = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress? invalidAddress = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType.InvalidAddress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress)}");
                invalidAddress = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationDisabledReasonRedirect? redirect = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationDisabledReasonDiscriminatorType.Redirect)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonRedirect), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonRedirect> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationDisabledReasonRedirect)}");
                redirect = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.TelemetryDestinationDisabledReason(
                discriminator?.Type,
                caller,

                sustainedFailure,

                invalidAddress,

                redirect
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.TelemetryDestinationDisabledReason value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsCaller)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonCaller), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonCaller?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationDisabledReasonCaller).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCaller(), typeInfo);
            }
            else if (value.IsSustainedFailure)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationDisabledReasonSustainedFailure).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSustainedFailure(), typeInfo);
            }
            else if (value.IsInvalidAddress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationDisabledReasonInvalidAddress).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInvalidAddress(), typeInfo);
            }
            else if (value.IsRedirect)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationDisabledReasonRedirect), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationDisabledReasonRedirect?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationDisabledReasonRedirect).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRedirect(), typeInfo);
            }
        }
    }
}