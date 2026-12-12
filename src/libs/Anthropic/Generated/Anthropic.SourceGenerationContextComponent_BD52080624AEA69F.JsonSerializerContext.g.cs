
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_BD52080624AEA69F
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_4C9DCB197D43CF31.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_8035F63A80576877.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_832A0878840AFBD8.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9203CF51C21FF441.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9E775041FFC20FE9.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_DB80E6A4A2F0CC5F.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_EE9F1471E6B270FF.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaIpAllowlistCannotRemoveLastRangeErrorDetails, global::Anthropic.BetaIpAllowlistDuplicateRangeErrorDetails, global::Anthropic.BetaIpAllowlistRangeTooBroadErrorDetails, global::Anthropic.BetaIpAllowlistTooManyChangesErrorDetails, global::Anthropic.BetaIpAllowlistTooManyRangesErrorDetails, global::Anthropic.BetaIpAllowlistWouldLockOutErrorDetails, global::Anthropic.BetaOrganizationTypeNotSupportedErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaIpAllowlistCannotRemoveLastRangeErrorDetails, global::Anthropic.BetaIpAllowlistDuplicateRangeErrorDetails, global::Anthropic.BetaIpAllowlistRangeTooBroadErrorDetails, global::Anthropic.BetaIpAllowlistTooManyChangesErrorDetails, global::Anthropic.BetaIpAllowlistTooManyRangesErrorDetails, global::Anthropic.BetaIpAllowlistWouldLockOutErrorDetails, global::Anthropic.BetaOrganizationTypeNotSupportedErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistCannotRemoveLastRangeErrorDetails, global::Anthropic.BetaIpAllowlistDuplicateRangeErrorDetails, global::Anthropic.BetaIpAllowlistRangeTooBroadErrorDetails, global::Anthropic.BetaIpAllowlistTooManyChangesErrorDetails, global::Anthropic.BetaIpAllowlistTooManyRangesErrorDetails, global::Anthropic.BetaIpAllowlistWouldLockOutErrorDetails, global::Anthropic.BetaOrganizationTypeNotSupportedErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0395.Create_SourceGenerationContextMetadataType_BD52080624AEA69F(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistCannotRemoveLastRangeErrorDetails, global::Anthropic.BetaIpAllowlistDuplicateRangeErrorDetails, global::Anthropic.BetaIpAllowlistRangeTooBroadErrorDetails, global::Anthropic.BetaIpAllowlistTooManyChangesErrorDetails, global::Anthropic.BetaIpAllowlistTooManyRangesErrorDetails, global::Anthropic.BetaIpAllowlistWouldLockOutErrorDetails, global::Anthropic.BetaOrganizationTypeNotSupportedErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0371.Create_SourceGenerationContextMetadataType_571B966F51764C2D(options);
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