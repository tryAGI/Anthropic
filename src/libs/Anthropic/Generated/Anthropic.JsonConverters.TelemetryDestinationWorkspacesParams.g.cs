#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class TelemetryDestinationWorkspacesParamsJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.TelemetryDestinationWorkspacesParams>
    {
        /// <inheritdoc />
        public override global::Anthropic.TelemetryDestinationWorkspacesParams Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.TelemetryDestinationWorkspacesAllParams? all = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminatorType.All)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesAllParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesAllParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesAllParams)}");
                all = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? include = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminatorType.Include)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams)}");
                include = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? exclude = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminatorType.Exclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams)}");
                exclude = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.TelemetryDestinationWorkspacesParams(
                discriminator?.Type,
                all,

                include,

                exclude
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.TelemetryDestinationWorkspacesParams value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsAll)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesAllParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesAllParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesAllParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAll(), typeInfo);
            }
            else if (value.IsInclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInclude(), typeInfo);
            }
            else if (value.IsExclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExclude(), typeInfo);
            }
        }
    }
}