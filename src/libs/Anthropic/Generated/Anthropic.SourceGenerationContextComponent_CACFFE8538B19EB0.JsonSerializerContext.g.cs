
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_CACFFE8538B19EB0
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_0C013C1FB699E972.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_122F3BADFD2E4A82.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_29FCF5276EBFFF7E.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_30EF071BF9FD9F83.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6431F4C9667AC462.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_65AC809A192EFC9C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_695C5785E5B7E123.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_7101EBDD3F5B2FA2.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_749E14368E0D5973.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9E50788F69BC4343.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B20DC17E360201D0.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B7651B2EDC1DDD0D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D36EDEA5FB3B887C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E2FE50035E659037.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_F899CC4F569B03C5.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaManagedAgentsBedrockSessionErrorEventErrorJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaManagedAgentsBedrockSessionErrorEventErrorJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0100.Create_BetaManagedAgentsBedrockSessionErrorEventError2(options);
                }
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockSessionErrorEventError?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0285.Create_NullableBetaManagedAgentsBedrockSessionErrorEventError2(options);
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