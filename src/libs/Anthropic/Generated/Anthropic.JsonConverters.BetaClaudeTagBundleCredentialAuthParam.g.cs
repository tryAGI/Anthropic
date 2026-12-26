#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaClaudeTagBundleCredentialAuthParamJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaClaudeTagBundleCredentialAuthParam>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaClaudeTagBundleCredentialAuthParam Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam? bearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Bearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuthParam)}");
                bearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam? basic = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Basic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuthParam)}");
                basic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam? gcpServiceAccountKey = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.GcpServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam)}");
                gcpServiceAccountKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam? oauth2JwtBearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthParamDiscriminatorType.Oauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam)}");
                oauth2JwtBearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaClaudeTagBundleCredentialAuthParam(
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
            global::Anthropic.BetaClaudeTagBundleCredentialAuthParam value,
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
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuthParam).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGcpServiceAccountKey(), typeInfo);
            }
            else if (value.IsOauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuthParam).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauth2JwtBearer(), typeInfo);
            }
        }
    }
}