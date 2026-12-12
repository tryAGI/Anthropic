
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_F191BCDC117A2F71
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_164436BC56443213.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_21771165856F749C.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_338E4AED55038C8D.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_5FB8473D262CA878.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_6175D4BFDCFAB3D8.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_8A6289C7BF1EAAE7.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_E4C210A74177BB35.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_F676EDD38ABDE4D2.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BaaConfirmationRequiredErrorDetails, global::Anthropic.ExternalKeyValidationFailedErrorDetails, global::Anthropic.ExternalKeyValidationTimedOutErrorDetails, global::Anthropic.KeyProfileMismatchErrorDetails, global::Anthropic.StorageProfileMismatchErrorDetails, global::Anthropic.UserProfileClearedErrorDetails, global::Anthropic.UserProfileNotFoundErrorDetails, global::Anthropic.WorkspacePolicyViolationErrorDetails>>(static () => new global::Anthropic.JsonConverters.AnyOfJsonConverter<global::Anthropic.BaaConfirmationRequiredErrorDetails, global::Anthropic.ExternalKeyValidationFailedErrorDetails, global::Anthropic.ExternalKeyValidationTimedOutErrorDetails, global::Anthropic.KeyProfileMismatchErrorDetails, global::Anthropic.StorageProfileMismatchErrorDetails, global::Anthropic.UserProfileClearedErrorDetails, global::Anthropic.UserProfileNotFoundErrorDetails, global::Anthropic.WorkspacePolicyViolationErrorDetails>());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BaaConfirmationRequiredErrorDetails, global::Anthropic.ExternalKeyValidationFailedErrorDetails, global::Anthropic.ExternalKeyValidationTimedOutErrorDetails, global::Anthropic.KeyProfileMismatchErrorDetails, global::Anthropic.StorageProfileMismatchErrorDetails, global::Anthropic.UserProfileClearedErrorDetails, global::Anthropic.UserProfileNotFoundErrorDetails, global::Anthropic.WorkspacePolicyViolationErrorDetails>))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0408.Create_SourceGenerationContextMetadataType_F191BCDC117A2F71(options);
                }
                if (type == typeof(global::Anthropic.AnyOf<global::Anthropic.BaaConfirmationRequiredErrorDetails, global::Anthropic.ExternalKeyValidationFailedErrorDetails, global::Anthropic.ExternalKeyValidationTimedOutErrorDetails, global::Anthropic.KeyProfileMismatchErrorDetails, global::Anthropic.StorageProfileMismatchErrorDetails, global::Anthropic.UserProfileClearedErrorDetails, global::Anthropic.UserProfileNotFoundErrorDetails, global::Anthropic.WorkspacePolicyViolationErrorDetails>?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0392.Create_SourceGenerationContextMetadataType_B270465B9BC9CEBF(options);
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