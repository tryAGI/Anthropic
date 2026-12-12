
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_E56C288F221B8D39
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_3630ECD1CE6A705C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_AB5C33159E34C649.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E6595327E9F65F58.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0405.Create_SourceGenerationContextMetadataType_E56C288F221B8D39(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaIpAllowlistChangesDisabledErrorDetails, global::Anthropic.BetaIpNotInAllowedRangeErrorDetails, global::Anthropic.BetaSandboxEgressRestrictedErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0352.Create_SourceGenerationContextMetadataType_00D9B0B555BC4995(options);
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