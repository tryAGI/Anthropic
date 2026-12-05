
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_B7738A3A87EAEB7D
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_0A5740B5F9C859C1.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_2241D5DD19840760.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_3D3ECD89A208679A.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9C5620C12BF4EF89.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B6F2B0CAB271F810.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C3B0E913668B8AA9.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E08FBAF990A11518.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaManagedAgentsBedrockEventParamsJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaManagedAgentsBedrockEventParamsJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockEventParams))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0087.Create_BetaManagedAgentsBedrockEventParams2(options);
                }
                if (type == typeof(global::Anthropic.BetaManagedAgentsBedrockEventParams?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0266.Create_NullableBetaManagedAgentsBedrockEventParams2(options);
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