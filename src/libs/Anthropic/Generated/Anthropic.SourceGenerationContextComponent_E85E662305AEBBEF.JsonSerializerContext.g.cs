
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_E85E662305AEBBEF
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_26E4878DC9B1AA9C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9C1329A41667DF45.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_C3314276E8CBDB61.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails, global::Anthropic.BetaSlackChannelSetUpSettingsConflictErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails, global::Anthropic.BetaSlackChannelSetUpSettingsConflictErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails, global::Anthropic.BetaSlackChannelSetUpSettingsConflictErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0434.Create_SourceGenerationContextMetadataType_E85E662305AEBBEF(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaCredentialAlreadyExistsErrorDetails, global::Anthropic.BetaCredentialHostInUseErrorDetails, global::Anthropic.BetaSlackChannelSetUpSettingsConflictErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0391.Create_SourceGenerationContextMetadataType_4813F0FE254E8F64(options);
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