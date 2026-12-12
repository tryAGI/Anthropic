
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_75B0C61C3B2F28A7
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_165F538FDCFF715D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_5283364C3A76C746.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_7385600FA19D4DF8.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_A271C670C1796749.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_CC9AAE878186A844.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_FD510838185E14FF.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaInvalidTagValueErrorDetails, global::Anthropic.BetaTagKeyArchivedErrorDetails, global::Anthropic.BetaTagValueArchivedErrorDetails, global::Anthropic.BetaTagValueNotOnListErrorDetails, global::Anthropic.BetaTooManyUnlistedTagValuesErrorDetails, global::Anthropic.BetaUnknownTagKeyErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaInvalidTagValueErrorDetails, global::Anthropic.BetaTagKeyArchivedErrorDetails, global::Anthropic.BetaTagValueArchivedErrorDetails, global::Anthropic.BetaTagValueNotOnListErrorDetails, global::Anthropic.BetaTooManyUnlistedTagValuesErrorDetails, global::Anthropic.BetaUnknownTagKeyErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaInvalidTagValueErrorDetails, global::Anthropic.BetaTagKeyArchivedErrorDetails, global::Anthropic.BetaTagValueArchivedErrorDetails, global::Anthropic.BetaTagValueNotOnListErrorDetails, global::Anthropic.BetaTooManyUnlistedTagValuesErrorDetails, global::Anthropic.BetaUnknownTagKeyErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0379.Create_SourceGenerationContextMetadataType_75B0C61C3B2F28A7(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaInvalidTagValueErrorDetails, global::Anthropic.BetaTagKeyArchivedErrorDetails, global::Anthropic.BetaTagValueArchivedErrorDetails, global::Anthropic.BetaTagValueNotOnListErrorDetails, global::Anthropic.BetaTooManyUnlistedTagValuesErrorDetails, global::Anthropic.BetaUnknownTagKeyErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0411.Create_SourceGenerationContextMetadataType_FEEBED6EBD0EFFD9(options);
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