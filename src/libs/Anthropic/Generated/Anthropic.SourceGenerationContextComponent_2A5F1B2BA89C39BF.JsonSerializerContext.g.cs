
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_2A5F1B2BA89C39BF
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_47A4702921F4B4BB.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_5C379687E1E1296A.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6D86610CEC0D7DB9.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_86AB74A1DD453D34.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_B30CD542D5F3A1E2.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C72E8AACD3604DE4.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C8D73B204E188831.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D8441917FDEEB1F1.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaRepositoryLimitExceededErrorDetails, global::Anthropic.BetaRepositoryNotAvailableErrorDetails, global::Anthropic.BetaRepositoryReadOnlyErrorDetails, global::Anthropic.BetaRepositoryRenamedErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaRepositoryLimitExceededErrorDetails, global::Anthropic.BetaRepositoryNotAvailableErrorDetails, global::Anthropic.BetaRepositoryReadOnlyErrorDetails, global::Anthropic.BetaRepositoryRenamedErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaRepositoryLimitExceededErrorDetails, global::Anthropic.BetaRepositoryNotAvailableErrorDetails, global::Anthropic.BetaRepositoryReadOnlyErrorDetails, global::Anthropic.BetaRepositoryRenamedErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0360.Create_SourceGenerationContextMetadataType_2A5F1B2BA89C39BF(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaBundleAttachmentNotSupportedErrorDetails, global::Anthropic.BetaBundleOnCallErrorDetails, global::Anthropic.BetaCmekNotRuledOutErrorDetails, global::Anthropic.BetaCmekOperationUnsupportedErrorDetails, global::Anthropic.BetaRepositoryLimitExceededErrorDetails, global::Anthropic.BetaRepositoryNotAvailableErrorDetails, global::Anthropic.BetaRepositoryReadOnlyErrorDetails, global::Anthropic.BetaRepositoryRenamedErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0366.Create_SourceGenerationContextMetadataType_4289CEA4386E0C5D(options);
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