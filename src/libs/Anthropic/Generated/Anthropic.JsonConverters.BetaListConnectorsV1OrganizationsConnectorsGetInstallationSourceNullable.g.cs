#nullable enable

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public sealed class BetaListConnectorsV1OrganizationsConnectorsGetInstallationSourceNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource?>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSourceExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSource? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Anthropic.BetaListConnectorsV1OrganizationsConnectorsGetInstallationSourceExtensions.ToValueString(value.Value));
            }
        }
    }
}
