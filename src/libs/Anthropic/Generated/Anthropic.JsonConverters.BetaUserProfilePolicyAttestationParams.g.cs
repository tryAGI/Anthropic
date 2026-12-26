#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaUserProfilePolicyAttestationParamsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaUserProfilePolicyAttestationParams>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaUserProfilePolicyAttestationParams Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaUserProfilePolicyAttestationListMatch? list = default;
            if (discriminator?.Type == global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminatorType.List)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationListMatch> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch)}");
                list = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaUserProfilePolicyAttestationDefinition? policy = default;
            if (discriminator?.Type == global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminatorType.Policy)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition)}");
                policy = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaUserProfilePolicyAttestationParams(
                discriminator?.Type,
                list,

                policy
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaUserProfilePolicyAttestationParams value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsList)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationListMatch?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickList(), typeInfo);
            }
            else if (value.IsPolicy)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationDefinition?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickPolicy(), typeInfo);
            }
        }
    }
}