#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaSpendLimitAutoRaiseRevertsToJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount? amount = default;
            if (discriminator?.Type == global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminatorType.Amount)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount)}");
                amount = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited? inherited = default;
            if (discriminator?.Type == global::Anthropic.BetaSpendLimitAutoRaiseRevertsToDiscriminatorType.Inherited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited)}");
                inherited = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo(
                discriminator?.Type,
                amount,

                inherited
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaSpendLimitAutoRaiseRevertsTo value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsAmount)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToAmount).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAmount(), typeInfo);
            }
            else if (value.IsInherited)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaSpendLimitAutoRaiseRevertsToInherited).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInherited(), typeInfo);
            }
        }
    }
}