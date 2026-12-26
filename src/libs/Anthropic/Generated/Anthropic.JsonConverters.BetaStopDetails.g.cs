#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaStopDetailsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaStopDetails>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaStopDetails Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaStopDetailsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaStopDetailsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaStopDetailsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaRefusalStopDetails? refusal = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.Refusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaRefusalStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaRefusalStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaRefusalStopDetails)}");
                refusal = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaPauseStopDetails? pauseTurn = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.PauseTurn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaPauseStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaPauseStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaPauseStopDetails)}");
                pauseTurn = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaMaxTokensStopDetails? maxTokens = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.MaxTokens)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaMaxTokensStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaMaxTokensStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaMaxTokensStopDetails)}");
                maxTokens = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaServerTimeoutStopDetails? serverTimeout = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.ServerTimeout)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaServerTimeoutStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaServerTimeoutStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaServerTimeoutStopDetails)}");
                serverTimeout = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaEndTurnStopDetails? endTurn = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.EndTurn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaEndTurnStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaEndTurnStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaEndTurnStopDetails)}");
                endTurn = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaToolUseStopDetails? toolUse = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.ToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaToolUseStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaToolUseStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaToolUseStopDetails)}");
                toolUse = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaStopSequenceStopDetails? stopSequence = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.StopSequence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaStopSequenceStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaStopSequenceStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaStopSequenceStopDetails)}");
                stopSequence = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaCompactionStopDetails? compaction = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.Compaction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaCompactionStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaCompactionStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaCompactionStopDetails)}");
                compaction = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaModelContextWindowExceededStopDetails? modelContextWindowExceeded = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.ModelContextWindowExceeded)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaModelContextWindowExceededStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaModelContextWindowExceededStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaModelContextWindowExceededStopDetails)}");
                modelContextWindowExceeded = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaSchemaEnforcementFailedStopDetails? schemaEnforcementFailed = default;
            if (discriminator?.Type == global::Anthropic.BetaStopDetailsDiscriminatorType.SchemaEnforcementFailed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSchemaEnforcementFailedStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSchemaEnforcementFailedStopDetails> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSchemaEnforcementFailedStopDetails)}");
                schemaEnforcementFailed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaStopDetails(
                discriminator?.Type,
                refusal,

                pauseTurn,

                maxTokens,

                serverTimeout,

                endTurn,

                toolUse,

                stopSequence,

                compaction,

                modelContextWindowExceeded,

                schemaEnforcementFailed
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaStopDetails value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsRefusal)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaRefusalStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaRefusalStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaRefusalStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickRefusal(), typeInfo);
            }
            else if (value.IsPauseTurn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaPauseStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaPauseStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaPauseStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPauseTurn(), typeInfo);
            }
            else if (value.IsMaxTokens)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaMaxTokensStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaMaxTokensStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaMaxTokensStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMaxTokens(), typeInfo);
            }
            else if (value.IsServerTimeout)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaServerTimeoutStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaServerTimeoutStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaServerTimeoutStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickServerTimeout(), typeInfo);
            }
            else if (value.IsEndTurn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaEndTurnStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaEndTurnStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaEndTurnStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEndTurn(), typeInfo);
            }
            else if (value.IsToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaToolUseStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaToolUseStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaToolUseStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickToolUse(), typeInfo);
            }
            else if (value.IsStopSequence)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaStopSequenceStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaStopSequenceStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaStopSequenceStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickStopSequence(), typeInfo);
            }
            else if (value.IsCompaction)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaCompactionStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaCompactionStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaCompactionStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCompaction(), typeInfo);
            }
            else if (value.IsModelContextWindowExceeded)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaModelContextWindowExceededStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaModelContextWindowExceededStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaModelContextWindowExceededStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelContextWindowExceeded(), typeInfo);
            }
            else if (value.IsSchemaEnforcementFailed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSchemaEnforcementFailedStopDetails), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSchemaEnforcementFailedStopDetails?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaSchemaEnforcementFailedStopDetails).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSchemaEnforcementFailed(), typeInfo);
            }
        }
    }
}