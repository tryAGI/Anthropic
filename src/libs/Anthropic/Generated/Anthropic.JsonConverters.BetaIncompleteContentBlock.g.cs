#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaIncompleteContentBlockJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaIncompleteContentBlock>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaIncompleteContentBlock Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteContentBlockDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteContentBlockDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteContentBlockDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaIncompleteTextBlock? incompleteText = default;
            if (discriminator?.Type == global::Anthropic.BetaIncompleteContentBlockDiscriminatorType.IncompleteText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteTextBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteTextBlock> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteTextBlock)}");
                incompleteText = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaIncompleteThinkingBlock? incompleteThinking = default;
            if (discriminator?.Type == global::Anthropic.BetaIncompleteContentBlockDiscriminatorType.IncompleteThinking)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteThinkingBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteThinkingBlock> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteThinkingBlock)}");
                incompleteThinking = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaIncompleteToolUseBlock? incompleteToolUse = default;
            if (discriminator?.Type == global::Anthropic.BetaIncompleteContentBlockDiscriminatorType.IncompleteToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteToolUseBlock> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteToolUseBlock)}");
                incompleteToolUse = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaIncompleteServerToolUseBlock? incompleteServerToolUse = default;
            if (discriminator?.Type == global::Anthropic.BetaIncompleteContentBlockDiscriminatorType.IncompleteServerToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteServerToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteServerToolUseBlock> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteServerToolUseBlock)}");
                incompleteServerToolUse = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaIncompleteMCPToolUseBlock? incompleteMcpToolUse = default;
            if (discriminator?.Type == global::Anthropic.BetaIncompleteContentBlockDiscriminatorType.IncompleteMcpToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteMCPToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteMCPToolUseBlock> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIncompleteMCPToolUseBlock)}");
                incompleteMcpToolUse = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaIncompleteContentBlock(
                discriminator?.Type,
                incompleteText,

                incompleteThinking,

                incompleteToolUse,

                incompleteServerToolUse,

                incompleteMcpToolUse
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaIncompleteContentBlock value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsIncompleteText)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteTextBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteTextBlock?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIncompleteTextBlock).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIncompleteText(), typeInfo);
            }
            else if (value.IsIncompleteThinking)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteThinkingBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteThinkingBlock?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIncompleteThinkingBlock).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIncompleteThinking(), typeInfo);
            }
            else if (value.IsIncompleteToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteToolUseBlock?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIncompleteToolUseBlock).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIncompleteToolUse(), typeInfo);
            }
            else if (value.IsIncompleteServerToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteServerToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteServerToolUseBlock?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIncompleteServerToolUseBlock).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIncompleteServerToolUse(), typeInfo);
            }
            else if (value.IsIncompleteMcpToolUse)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIncompleteMCPToolUseBlock), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIncompleteMCPToolUseBlock?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIncompleteMCPToolUseBlock).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIncompleteMcpToolUse(), typeInfo);
            }
        }
    }
}