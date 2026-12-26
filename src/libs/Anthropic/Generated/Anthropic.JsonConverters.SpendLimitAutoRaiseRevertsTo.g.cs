#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class SpendLimitAutoRaiseRevertsToJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.SpendLimitAutoRaiseRevertsTo>
    {
        /// <inheritdoc />
        public override global::Anthropic.SpendLimitAutoRaiseRevertsTo Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? amount = default;
            if (discriminator?.Type == global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminatorType.Amount)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount)}");
                amount = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? inherited = default;
            if (discriminator?.Type == global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminatorType.Inherited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited)}");
                inherited = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.SpendLimitAutoRaiseRevertsTo(
                discriminator?.Type,
                amount,

                inherited
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.SpendLimitAutoRaiseRevertsTo value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsAmount)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAmount(), typeInfo);
            }
            else if (value.IsInherited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInherited(), typeInfo);
            }
        }
    }
}