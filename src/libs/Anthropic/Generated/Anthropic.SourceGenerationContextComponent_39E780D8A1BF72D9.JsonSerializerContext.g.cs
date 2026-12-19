
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_39E780D8A1BF72D9
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_4A57B147224EEB1A.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_88A7F82BEB052D18.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D210893CB0782003.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E6F23159C8A83A16.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_ED34BBE0066240D8.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.TelemetryDestinationDisabledReasonJsonConverter>(static () => new global::Anthropic.JsonConverters.TelemetryDestinationDisabledReasonJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.TelemetryDestinationDisabledReason))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0427.Create_TelemetryDestinationDisabledReason2(options);
                }
                if (type == typeof(global::Anthropic.TelemetryDestinationDisabledReason?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0332.Create_NullableTelemetryDestinationDisabledReason2(options);
                }
                global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? additional = null;
                ResolveAdditionalTypeInfo(type, options, ref additional);
                return additional;
            }

            static partial void ResolveAdditionalTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options,
                ref global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? result);
        }

    }
}