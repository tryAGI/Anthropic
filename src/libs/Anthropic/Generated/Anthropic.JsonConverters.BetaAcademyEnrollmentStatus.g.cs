#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class BetaAcademyEnrollmentStatusJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.BetaAcademyEnrollmentStatus>
    {
        /// <inheritdoc />
        public override global::Anthropic.BetaAcademyEnrollmentStatus Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentStatusDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentStatusDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaAcademyEnrollmentStatusDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? enrolled = default;
            if (discriminator?.Type == global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType.Enrolled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus)}");
                enrolled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaAcademyEnrollmentInProgressStatus? inProgress = default;
            if (discriminator?.Type == global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType.InProgress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentInProgressStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentInProgressStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaAcademyEnrollmentInProgressStatus)}");
                inProgress = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaAcademyEnrollmentCompletedStatus? completed = default;
            if (discriminator?.Type == global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType.Completed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentCompletedStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentCompletedStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaAcademyEnrollmentCompletedStatus)}");
                completed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? withdrawn = default;
            if (discriminator?.Type == global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType.Withdrawn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus)}");
                withdrawn = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.BetaAcademyEnrollmentStatus(
                discriminator?.Type,
                enrolled,

                inProgress,

                completed,

                withdrawn
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Anthropic.BetaAcademyEnrollmentStatus value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsEnrolled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnrolled(), typeInfo);
            }
            else if (value.IsInProgress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentInProgressStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentInProgressStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaAcademyEnrollmentInProgressStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInProgress(), typeInfo);
            }
            else if (value.IsCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentCompletedStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentCompletedStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaAcademyEnrollmentCompletedStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCompleted(), typeInfo);
            }
            else if (value.IsWithdrawn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWithdrawn(), typeInfo);
            }
        }
    }
}