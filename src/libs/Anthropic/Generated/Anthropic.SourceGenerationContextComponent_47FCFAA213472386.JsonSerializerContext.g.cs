
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_47FCFAA213472386
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_203892CCEA9E4F9B.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_2F1015255C5CDD96.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_4D00CFFD25B93C1E.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_82372B8E2A81BA1B.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9347BC15E2564ED5.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaLinkedBillingRequiredErrorDetails, global::Anthropic.BetaOrganizationMcpServersDisabledErrorDetails, global::Anthropic.BetaOrganizationMediaUrlsDisabledErrorDetails, global::Anthropic.BetaUserProfileBillingNotAuthorizedErrorDetails, global::Anthropic.BetaUserProfileNotBillableErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BetaLinkedBillingRequiredErrorDetails, global::Anthropic.BetaOrganizationMcpServersDisabledErrorDetails, global::Anthropic.BetaOrganizationMediaUrlsDisabledErrorDetails, global::Anthropic.BetaUserProfileBillingNotAuthorizedErrorDetails, global::Anthropic.BetaUserProfileNotBillableErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaLinkedBillingRequiredErrorDetails, global::Anthropic.BetaOrganizationMcpServersDisabledErrorDetails, global::Anthropic.BetaOrganizationMediaUrlsDisabledErrorDetails, global::Anthropic.BetaUserProfileBillingNotAuthorizedErrorDetails, global::Anthropic.BetaUserProfileNotBillableErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0391.Create_SourceGenerationContextMetadataType_47FCFAA213472386(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BetaLinkedBillingRequiredErrorDetails, global::Anthropic.BetaOrganizationMcpServersDisabledErrorDetails, global::Anthropic.BetaOrganizationMediaUrlsDisabledErrorDetails, global::Anthropic.BetaUserProfileBillingNotAuthorizedErrorDetails, global::Anthropic.BetaUserProfileNotBillableErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0389.Create_SourceGenerationContextMetadataType_3E65CE710AD58717(options);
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