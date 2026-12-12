
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6E7DFEFB9E5B8351
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_1473B882083DB0CB.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_473287F8298DBA71.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6B5CB6B7D71C3BB4.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_709EE91AFCD7239A.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_8219E7AD6AEFA4B4.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_82E59B6E81E2EE56.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_845329E590653936.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_A7584F0930C2D4DC.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_BD9A9C3291DA376D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C5EBEE9E7A089541.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_F7438A6A546AE286.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaAnalyticsFlatCostGroup))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0013.Create_BetaAnalyticsFlatCostGroup(options);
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