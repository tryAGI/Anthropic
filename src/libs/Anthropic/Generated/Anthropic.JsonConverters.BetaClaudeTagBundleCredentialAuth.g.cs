#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaClaudeTagBundleCredentialAuthJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaClaudeTagBundleCredentialAuth>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaClaudeTagBundleCredentialAuth Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth? bearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.Bearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth)}");
                bearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth? basic = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.Basic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth)}");
                basic = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth? anthropicOidc = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.AnthropicOidc)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth)}");
                anthropicOidc = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth? awsSigv4 = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.AwsSigv4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth)}");
                awsSigv4 = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth? bodyParam = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.BodyParam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth)}");
                bodyParam = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth? gcpServiceAccountKey = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth)}");
                gcpServiceAccountKey = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth? mcpOauth = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.McpOauth)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth)}");
                mcpOauth = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth? oauth2AuthorizationCode = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2AuthorizationCode)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth)}");
                oauth2AuthorizationCode = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth? oauth2ClientCredentials = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2ClientCredentials)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth)}");
                oauth2ClientCredentials = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth? oauth2JwtBearer = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.Oauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth)}");
                oauth2JwtBearer = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth? gcpIap = default;
            if (discriminator?.Type == global::Anthropic.BetaClaudeTagBundleCredentialAuthDiscriminatorType.GcpIap)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth)}");
                gcpIap = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaClaudeTagBundleCredentialAuth(
                discriminator?.Type,
                bearer,

                basic,

                anthropicOidc,

                awsSigv4,

                bodyParam,

                gcpServiceAccountKey,

                mcpOauth,

                oauth2AuthorizationCode,

                oauth2ClientCredentials,

                oauth2JwtBearer,

                gcpIap
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaClaudeTagBundleCredentialAuth value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialBearerAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBearer(), typeInfo);
            }
            else if (value.IsBasic)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialBasicAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBasic(), typeInfo);
            }
            else if (value.IsAnthropicOidc)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialAnthropicOidcAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAnthropicOidc(), typeInfo);
            }
            else if (value.IsAwsSigv4)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialAwsSigv4Auth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAwsSigv4(), typeInfo);
            }
            else if (value.IsBodyParam)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialBodyParamAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickBodyParam(), typeInfo);
            }
            else if (value.IsGcpServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpServiceAccountKeyAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGcpServiceAccountKey(), typeInfo);
            }
            else if (value.IsMcpOauth)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialMcpOauthAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMcpOauth(), typeInfo);
            }
            else if (value.IsOauth2AuthorizationCode)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2AuthorizationCodeAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauth2AuthorizationCode(), typeInfo);
            }
            else if (value.IsOauth2ClientCredentials)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2ClientCredentialsAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauth2ClientCredentials(), typeInfo);
            }
            else if (value.IsOauth2JwtBearer)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialOauth2JwtBearerAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickOauth2JwtBearer(), typeInfo);
            }
            else if (value.IsGcpIap)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaClaudeTagBundleCredentialGcpIapAuth).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickGcpIap(), typeInfo);
            }
        }
    }
}