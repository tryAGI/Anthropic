
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_8920064F0B436CF7
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_9990036B31886624.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_99D9F29AF208D683.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_D8823D3E5E99D71E.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E8A6E5DDBFC01987.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_EB25740097419335.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_F2DA15B743EC820B.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_FAF313897586D3AC.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaCmekKeyDisabledErrorDetails, global::Anthropic.BetaConnectorPreviouslyRemovedErrorDetails, global::Anthropic.BetaConnectorRequestDeniedErrorDetails, global::Anthropic.BetaConnectorRequiresSetupErrorDetails, global::Anthropic.BetaConnectorUnavailableErrorDetails, global::Anthropic.BetaLegalAttestationRequiredErrorDetails, global::Anthropic.BetaTooManyConnectorRequestsErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaCmekKeyDisabledErrorDetails, global::Anthropic.BetaConnectorPreviouslyRemovedErrorDetails, global::Anthropic.BetaConnectorRequestDeniedErrorDetails, global::Anthropic.BetaConnectorRequiresSetupErrorDetails, global::Anthropic.BetaConnectorUnavailableErrorDetails, global::Anthropic.BetaLegalAttestationRequiredErrorDetails, global::Anthropic.BetaTooManyConnectorRequestsErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaCmekKeyDisabledErrorDetails, global::Anthropic.BetaConnectorPreviouslyRemovedErrorDetails, global::Anthropic.BetaConnectorRequestDeniedErrorDetails, global::Anthropic.BetaConnectorRequiresSetupErrorDetails, global::Anthropic.BetaConnectorUnavailableErrorDetails, global::Anthropic.BetaLegalAttestationRequiredErrorDetails, global::Anthropic.BetaTooManyConnectorRequestsErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0383.Create_SourceGenerationContextMetadataType_8920064F0B436CF7(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaCmekKeyDisabledErrorDetails, global::Anthropic.BetaConnectorPreviouslyRemovedErrorDetails, global::Anthropic.BetaConnectorRequestDeniedErrorDetails, global::Anthropic.BetaConnectorRequiresSetupErrorDetails, global::Anthropic.BetaConnectorUnavailableErrorDetails, global::Anthropic.BetaLegalAttestationRequiredErrorDetails, global::Anthropic.BetaTooManyConnectorRequestsErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0386.Create_SourceGenerationContextMetadataType_9799A99475B42E58(options);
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