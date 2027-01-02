
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_1C81C4133BF9081E
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_27934DD227C9202C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_27BAD2D2315F48CB.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_4D466A921FCF6937.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_5CACC7CCF435B620.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6CCF4F0E18ABCB52.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_839F4086EB151D2F.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9B9E63F7F6722DDB.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_A05A25DBD0A36F05.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_AC9046437F4FEF29.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B2F509E855F2B7A7.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_CF856260256D1D3D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E2833E5D2EF2C913.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaClaudeTagBundleCredentialAuthJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuth))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0034.Create_BetaClaudeTagBundleCredentialAuth2(options);
                }
                if (type == typeof(global::Anthropic.BetaClaudeTagBundleCredentialAuth?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0286.Create_NullableBetaClaudeTagBundleCredentialAuth2(options);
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