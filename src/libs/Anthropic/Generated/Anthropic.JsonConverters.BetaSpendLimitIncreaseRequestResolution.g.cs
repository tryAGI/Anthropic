#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaSpendLimitIncreaseRequestResolutionJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaSpendLimitIncreaseRequestResolution>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaSpendLimitIncreaseRequestResolution Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? decision = default;
            if (discriminator?.Type == global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.Decision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution)}");
                decision = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? autoApproval = default;
            if (discriminator?.Type == global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution)}");
                autoApproval = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaSpendLimitIncreaseRequestResolution(
                discriminator?.Type,
                decision,

                autoApproval
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaSpendLimitIncreaseRequestResolution value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsDecision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDecision(), typeInfo);
            }
            else if (value.IsAutoApproval)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoApproval(), typeInfo);
            }
        }
    }
}