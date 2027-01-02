
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaAcademyEnrollmentStatusDiscriminatorType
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
    public static class BetaAcademyEnrollmentStatusDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAcademyEnrollmentStatusDiscriminatorType value)
        {
            return value switch
            {
                BetaAcademyEnrollmentStatusDiscriminatorType.Completed => "completed",
                BetaAcademyEnrollmentStatusDiscriminatorType.Enrolled => "enrolled",
                BetaAcademyEnrollmentStatusDiscriminatorType.InProgress => "in_progress",
                BetaAcademyEnrollmentStatusDiscriminatorType.Withdrawn => "withdrawn",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAcademyEnrollmentStatusDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "completed" => BetaAcademyEnrollmentStatusDiscriminatorType.Completed,
                "enrolled" => BetaAcademyEnrollmentStatusDiscriminatorType.Enrolled,
                "in_progress" => BetaAcademyEnrollmentStatusDiscriminatorType.InProgress,
                "withdrawn" => BetaAcademyEnrollmentStatusDiscriminatorType.Withdrawn,
                _ => null,
            };
        }
    }
}