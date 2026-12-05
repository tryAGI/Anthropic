
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6FBD58DA406BA789
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_121CF46282E39BAB.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_36F18E395B074443.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_489DCD7E68B5D848.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6E2CB6F1020F2F12.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_73DA30D7797F8205.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_A43D522F26B86CCA.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_FC3FCCE11D71BDDE.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaManagedAgentsBedrockInputEventJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaManagedAgentsBedrockInputEventJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockInputEvent))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0088.Create_BetaManagedAgentsBedrockInputEvent2(options);
                }
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockInputEvent?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0266.Create_NullableBetaManagedAgentsBedrockInputEvent2(options);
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