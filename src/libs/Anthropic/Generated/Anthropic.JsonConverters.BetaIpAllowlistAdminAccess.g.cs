#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaIpAllowlistAdminAccessJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaIpAllowlistAdminAccess>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaIpAllowlistAdminAccess Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIpAllowlistAdminAccessDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIpAllowlistAdminAccessDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIpAllowlistAdminAccessDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress? anyAddress = default;
            if (discriminator?.Type == global::Anthropic.BetaIpAllowlistAdminAccessDiscriminatorType.AnyAddress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress)}");
                anyAddress = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly? listedAddressesOnly = default;
            if (discriminator?.Type == global::Anthropic.BetaIpAllowlistAdminAccessDiscriminatorType.ListedAddressesOnly)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly)}");
                listedAddressesOnly = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaIpAllowlistAdminAccess(
                discriminator?.Type,
                anyAddress,

                listedAddressesOnly
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaIpAllowlistAdminAccess value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsAnyAddress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIpAllowlistAdminAccessAnyAddress).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAnyAddress(), typeInfo);
            }
            else if (value.IsListedAddressesOnly)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaIpAllowlistAdminAccessListedAddressesOnly).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickListedAddressesOnly(), typeInfo);
            }
        }
    }
}