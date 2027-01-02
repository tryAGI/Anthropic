
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_D7EF8DF7AB00ABC9
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_1427FD0EA40E3053.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_2C373A8CF8CAB377.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_58C6E56C4C34D6ED.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_7B2DB7427BECDD2A.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C9D68D218A0C8E6D.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthUpdateJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthUpdateJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0034.Create_BetaClaudeTagBundleCredentialAuthUpdate2(options);
                }
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuthUpdate?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0287.Create_NullableBetaClaudeTagBundleCredentialAuthUpdate2(options);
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