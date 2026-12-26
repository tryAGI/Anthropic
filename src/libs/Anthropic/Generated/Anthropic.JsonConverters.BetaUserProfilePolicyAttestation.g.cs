#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaUserProfilePolicyAttestationJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaUserProfilePolicyAttestation>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaUserProfilePolicyAttestation Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaUserProfilePolicyAttestationListMatch? list = default;
            if (discriminator?.Type == global::Anthropic.BetaUserProfilePolicyAttestationDiscriminatorType.List)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationListMatch> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch)}");
                list = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaUserProfilePolicyAttestationDefinition? policy = default;
            if (discriminator?.Type == global::Anthropic.BetaUserProfilePolicyAttestationDiscriminatorType.Policy)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationDefinition> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition)}");
                policy = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? unspecified = default;
            if (discriminator?.Type == global::Anthropic.BetaUserProfilePolicyAttestationDiscriminatorType.Unspecified)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified)}");
                unspecified = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaUserProfilePolicyAttestation(
                discriminator?.Type,
                list,

                policy,

                unspecified
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaUserProfilePolicyAttestation value,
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
            else if (value.IsUnspecified)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUnspecified(), typeInfo);
            }
        }
    }
}