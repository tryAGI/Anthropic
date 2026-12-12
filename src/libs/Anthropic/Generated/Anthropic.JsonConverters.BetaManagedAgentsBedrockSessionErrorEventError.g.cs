#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaManagedAgentsBedrockSessionErrorEventErrorJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaManagedAgentsUnknownError? unknownError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.UnknownError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsUnknownError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsUnknownError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsUnknownError)}");
                unknownError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsModelOverloadedError? modelOverloadedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelOverloadedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelOverloadedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelOverloadedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsModelOverloadedError)}");
                modelOverloadedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsModelRateLimitedError? modelRateLimitedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRateLimitedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelRateLimitedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelRateLimitedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsModelRateLimitedError)}");
                modelRateLimitedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsModelRequestFailedError? modelRequestFailedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ModelRequestFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelRequestFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelRequestFailedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsModelRequestFailedError)}");
                modelRequestFailedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsMcpConnectionFailedError? mcpConnectionFailedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpConnectionFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError)}");
                mcpConnectionFailedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError? mcpAuthenticationFailedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.McpAuthenticationFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError)}");
                mcpAuthenticationFailedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsToolUseLimitReachedError? toolUseLimitReachedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.ToolUseLimitReachedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError)}");
                toolUseLimitReachedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsCompactionLimitReachedError? compactionLimitReachedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.CompactionLimitReachedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError)}");
                compactionLimitReachedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsS3AccessDeniedError? s3AccessDeniedError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3AccessDeniedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3AccessDeniedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3AccessDeniedError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsS3AccessDeniedError)}");
                s3AccessDeniedError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsS3NotFoundError? s3NotFoundError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3NotFoundError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3NotFoundError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3NotFoundError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsS3NotFoundError)}");
                s3NotFoundError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsS3MountError? s3MountError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3MountError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3MountError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3MountError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsS3MountError)}");
                s3MountError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsS3CopyError? s3CopyError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.S3CopyError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3CopyError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3CopyError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsS3CopyError)}");
                s3CopyError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsMountPathConflictError? mountPathConflictError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.MountPathConflictError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMountPathConflictError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMountPathConflictError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsMountPathConflictError)}");
                mountPathConflictError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaManagedAgentsWorkingDirectoryError? workingDirectoryError = default;
            if (discriminator?.Type == global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventErrorDiscriminatorType.WorkingDirectoryError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsWorkingDirectoryError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsWorkingDirectoryError> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaManagedAgentsWorkingDirectoryError)}");
                workingDirectoryError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError(
                discriminator?.Type,
                unknownError,

                modelOverloadedError,

                modelRateLimitedError,

                modelRequestFailedError,

                mcpConnectionFailedError,

                mcpAuthenticationFailedError,

                toolUseLimitReachedError,

                compactionLimitReachedError,

                s3AccessDeniedError,

                s3NotFoundError,

                s3MountError,

                s3CopyError,

                mountPathConflictError,

                workingDirectoryError
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsUnknownError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsUnknownError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsUnknownError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsUnknownError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickUnknownError(), typeInfo);
            }
            else if (value.IsModelOverloadedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelOverloadedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelOverloadedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsModelOverloadedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelOverloadedError(), typeInfo);
            }
            else if (value.IsModelRateLimitedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelRateLimitedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelRateLimitedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsModelRateLimitedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelRateLimitedError(), typeInfo);
            }
            else if (value.IsModelRequestFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsModelRequestFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsModelRequestFailedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsModelRequestFailedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickModelRequestFailedError(), typeInfo);
            }
            else if (value.IsMcpConnectionFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMcpConnectionFailedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsMcpConnectionFailedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMcpConnectionFailedError(), typeInfo);
            }
            else if (value.IsMcpAuthenticationFailedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsMcpAuthenticationFailedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMcpAuthenticationFailedError(), typeInfo);
            }
            else if (value.IsToolUseLimitReachedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsToolUseLimitReachedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsToolUseLimitReachedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickToolUseLimitReachedError(), typeInfo);
            }
            else if (value.IsCompactionLimitReachedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsCompactionLimitReachedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsCompactionLimitReachedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCompactionLimitReachedError(), typeInfo);
            }
            else if (value.IsS3AccessDeniedError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3AccessDeniedError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3AccessDeniedError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsS3AccessDeniedError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickS3AccessDeniedError(), typeInfo);
            }
            else if (value.IsS3NotFoundError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3NotFoundError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3NotFoundError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsS3NotFoundError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickS3NotFoundError(), typeInfo);
            }
            else if (value.IsS3MountError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3MountError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3MountError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsS3MountError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickS3MountError(), typeInfo);
            }
            else if (value.IsS3CopyError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsS3CopyError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsS3CopyError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsS3CopyError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickS3CopyError(), typeInfo);
            }
            else if (value.IsMountPathConflictError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsMountPathConflictError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsMountPathConflictError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsMountPathConflictError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickMountPathConflictError(), typeInfo);
            }
            else if (value.IsWorkingDirectoryError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaManagedAgentsWorkingDirectoryError), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaManagedAgentsWorkingDirectoryError?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaManagedAgentsWorkingDirectoryError).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWorkingDirectoryError(), typeInfo);
            }
        }
    }
}