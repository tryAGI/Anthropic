
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum AcademyEnrollmentStatusDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Enrolled,
        /// <summary>
        ///
        /// </summary>
        InProgress,
        /// <summary>
        ///
        /// </summary>
        Withdrawn,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AcademyEnrollmentStatusDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AcademyEnrollmentStatusDiscriminatorType value)
        {
            return value switch
            {
                AcademyEnrollmentStatusDiscriminatorType.Completed => "completed",
                AcademyEnrollmentStatusDiscriminatorType.Enrolled => "enrolled",
                AcademyEnrollmentStatusDiscriminatorType.InProgress => "in_progress",
                AcademyEnrollmentStatusDiscriminatorType.Withdrawn => "withdrawn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AcademyEnrollmentStatusDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "completed" => AcademyEnrollmentStatusDiscriminatorType.Completed,
                "enrolled" => AcademyEnrollmentStatusDiscriminatorType.Enrolled,
                "in_progress" => AcademyEnrollmentStatusDiscriminatorType.InProgress,
                "withdrawn" => AcademyEnrollmentStatusDiscriminatorType.Withdrawn,
                _ => null,
            };
        }
    }
}