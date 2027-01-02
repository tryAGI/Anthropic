
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_E68552FA12BFD152
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_1427FD0EA40E3053.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C0EE03A7C0FE734C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C9D68D218A0C8E6D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D2B9F9EF035EA935.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D84664F49F2F8DEA.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthParamJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthParamJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthParam))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0034.Create_BetaClaudeTagBundleCredentialAuthParam2(options);
                }
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthParam?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0287.Create_NullableBetaClaudeTagBundleCredentialAuthParam2(options);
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