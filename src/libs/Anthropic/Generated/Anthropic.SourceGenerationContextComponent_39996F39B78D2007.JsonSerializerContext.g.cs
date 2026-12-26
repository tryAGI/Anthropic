
#nullable enable
namespace Anthropic
{
    /// <summary>Source-generated JSON metadata for this scope.</summary>
    internal static partial class SourceGenerationContextComponent_39996F39B78D2007
    {

        internal static readonly global::Anthropic.SourceGenerationContextMetadataScope MetadataScope = new(
                new SharedMetadataResolver(),
                new global::System.Func<global::Anthropic.SourceGenerationContextMetadataScope>[] {
                    static () => global::Anthropic.SourceGenerationContextComponent_2D144BF1BF1B3F10.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_2E46DE7693FF35AE.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_9AD5501976BB8E2E.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_DC1807FEAB3F7476.MetadataScope,                    static () => global::Anthropic.SourceGenerationContextComponent_EF88A9CCA67E3391.MetadataScope,
                }, ContributeConverters);
        internal static global::System.Text.Json.Serialization.JsonSerializerContext Default => MetadataScope.Default;

        /// <summary>Adds converters required by this scope.</summary>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options) => MetadataScope.AddConverters(options);

        #pragma warning disable CS0612, CS0618 // Generated converters may target deprecated API models.
        private static void ContributeConverters(global::Anthropic.SourceGenerationContextMetadataScope.ConverterCollector collector)
        {
            collector.AddEager<global::Anthropic.JsonConverters.AcademyEnrollmentStatusJsonConverter>(static () => new global::Anthropic.JsonConverters.AcademyEnrollmentStatusJsonConverter());
            collector.AddEager<global::Anthropic.JsonConverters.UnixTimestampJsonConverter>(static () => new global::Anthropic.JsonConverters.UnixTimestampJsonConverter());
        }
        #pragma warning restore CS0612, CS0618

        private sealed partial class SharedMetadataResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type, global::System.Text.Json.JsonSerializerOptions options)
            {
                if (type == typeof(global::Anthropic.AcademyEnrollmentStatus))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0000.Create_AcademyEnrollmentStatus2(options);
                }
                if (type == typeof(global::Anthropic.AcademyEnrollmentStatus?))
                {
                    return global::Anthropic.SourceGenerationContextMetadata0FactoryBatch0280.Create_NullableAcademyEnrollmentStatus2(options);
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