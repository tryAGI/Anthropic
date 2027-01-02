#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaClaudeTagBundleCredentialAuthUpdateJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? bearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Bearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam)}");
                bearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? basic = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Basic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam)}");
                basic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate? gcpServiceAccountKey = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.GcpServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate)}");
                gcpServiceAccountKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate? oauth2JwtBearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdateDiscriminatorType.Oauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate)}");
                oauth2JwtBearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate(
                discriminator?.Type,
                bearer,

                basic,

                gcpServiceAccountKey,

                oauth2JwtBearer
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBearer(), typeInfo);
            }
            else if (value.IsBasic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBasic(), typeInfo);
            }
            else if (value.IsGcpServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthUpdate).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGcpServiceAccountKey(), typeInfo);
            }
            else if (value.IsOauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthUpdate).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauth2JwtBearer(), typeInfo);
            }
        }
    }
}