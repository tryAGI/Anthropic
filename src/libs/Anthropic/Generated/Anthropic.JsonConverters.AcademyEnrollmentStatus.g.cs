#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Anthropic.JsonConverters
{
    /// <inheritdoc />
    public class AcademyEnrollmentStatusJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Anthropic.AcademyEnrollmentStatus>
    {
        /// <inheritdoc />
        public override global::Anthropic.AcademyEnrollmentStatus Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentStatusDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentStatusDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.AcademyEnrollmentStatusDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Anthropic.AcademyEnrollmentEnrolledStatus? enrolled = default;
            if (discriminator?.Type == global::Anthropic.AcademyEnrollmentStatusDiscriminatorType.Enrolled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentEnrolledStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentEnrolledStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.AcademyEnrollmentEnrolledStatus)}");
                enrolled = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.AcademyEnrollmentInProgressStatus? inProgress = default;
            if (discriminator?.Type == global::Anthropic.AcademyEnrollmentStatusDiscriminatorType.InProgress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentInProgressStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentInProgressStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.AcademyEnrollmentInProgressStatus)}");
                inProgress = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.AcademyEnrollmentCompletedStatus? completed = default;
            if (discriminator?.Type == global::Anthropic.AcademyEnrollmentStatusDiscriminatorType.Completed)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentCompletedStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentCompletedStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.AcademyEnrollmentCompletedStatus)}");
                completed = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Anthropic.AcademyEnrollmentWithdrawnStatus? withdrawn = default;
            if (discriminator?.Type == global::Anthropic.AcademyEnrollmentStatusDiscriminatorType.Withdrawn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentWithdrawnStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentWithdrawnStatus> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Anthropic.AcademyEnrollmentWithdrawnStatus)}");
                withdrawn = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Anthropic.AcademyEnrollmentStatus(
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
            global::Anthropic.AcademyEnrollmentStatus value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");
            typeInfoResolver = global::Anthropic.AutoSDKJsonMetadataCachedResolver.Instance;

            if (value.IsEnrolled)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentEnrolledStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentEnrolledStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.AcademyEnrollmentEnrolledStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickEnrolled(), typeInfo);
            }
            else if (value.IsInProgress)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentInProgressStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentInProgressStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.AcademyEnrollmentInProgressStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickInProgress(), typeInfo);
            }
            else if (value.IsCompleted)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentCompletedStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentCompletedStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.AcademyEnrollmentCompletedStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickCompleted(), typeInfo);
            }
            else if (value.IsWithdrawn)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Anthropic.AcademyEnrollmentWithdrawnStatus), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Anthropic.AcademyEnrollmentWithdrawnStatus?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Anthropic.AcademyEnrollmentWithdrawnStatus).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickWithdrawn(), typeInfo);
            }
        }
    }
}