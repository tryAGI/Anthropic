#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class SpendLimitIncreaseRequestResolutionJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.SpendLimitIncreaseRequestResolution>
    {
        /// <inheritdoc />
        public override global::Anthropic.SpendLimitIncreaseRequestResolution Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.SpendLimitIncreaseRequestDecisionResolution? decision = default;
            if (discriminator?.Type == global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminatorType.Decision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution)}");
                decision = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution? autoApproval = default;
            if (discriminator?.Type == global::Anthropic.SpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution)}");
                autoApproval = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.SpendLimitIncreaseRequestResolution(
                discriminator?.Type,
                decision,

                autoApproval
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.SpendLimitIncreaseRequestResolution value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsDecision)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitIncreaseRequestDecisionResolution?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.SpendLimitIncreaseRequestDecisionResolution).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickDecision(), typeInfo);
            }
            else if (value.IsAutoApproval)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.SpendLimitIncreaseRequestAutoApprovalResolution).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAutoApproval(), typeInfo);
            }
        }
    }
}