#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class TelemetryDestinationWorkspacesJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.TelemetryDestinationWorkspaces>
    {
        /// <inheritdoc />
        public override global::Anthropic.TelemetryDestinationWorkspaces Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.TelemetryDestinationWorkspacesAll? all = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesDiscriminatorType.All)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesAll), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesAll> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesAll)}");
                all = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationWorkspacesInclude? include = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesDiscriminatorType.Include)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesInclude), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesInclude> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesInclude)}");
                include = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.TelemetryDestinationWorkspacesExclude? exclude = default;
            if (discriminator?.Type == global::Anthropic.TelemetryDestinationWorkspacesDiscriminatorType.Exclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesExclude), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesExclude> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.TelemetryDestinationWorkspacesExclude)}");
                exclude = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.TelemetryDestinationWorkspaces(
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
            global::Anthropic.TelemetryDestinationWorkspaces value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsAll)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesAll), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesAll?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesAll).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAll(), typeInfo);
            }
            else if (value.IsInclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesInclude), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesInclude?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesInclude).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInclude(), typeInfo);
            }
            else if (value.IsExclude)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.TelemetryDestinationWorkspacesExclude), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.TelemetryDestinationWorkspacesExclude?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.TelemetryDestinationWorkspacesExclude).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickExclude(), typeInfo);
            }
        }
    }
}