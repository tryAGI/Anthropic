
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_6B1BCDF60153A55C
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_36A9C652302EF67D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_37A4D193E1B036CA.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_5CDF2FD686454BE9.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6C953EECA5BD2A76.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_817F561B7DFDBF39.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_8CAEC58C0BEB0C46.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_A03A6C380CDC5C34.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_AC433DC064E7A357.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B5AD7363C85EBEED.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E489047A90E207BF.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_F6FD3CB68199875A.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.BetaStopDetailsJsonConverter>(static () => new global::Anthropic.JsonConverters.BetaStopDetailsJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.BetaStopDetails))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0200.Create_BetaStopDetails(options);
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