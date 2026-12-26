
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Default Value: created_at
    /// </summary>
    public enum AcademyEnrollmentListOrderBy
    {
        /// <summary>
        ///
        /// </summary>
        CreatedAt,
        /// <summary>
        ///
        /// </summary>
        UpdatedAt,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AcademyEnrollmentListOrderByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AcademyEnrollmentListOrderBy value)
        {
            return value switch
            {
                AcademyEnrollmentListOrderBy.CreatedAt => "created_at",
                AcademyEnrollmentListOrderBy.UpdatedAt => "updated_at",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AcademyEnrollmentListOrderBy? ToEnum(string value)
        {
            return value switch
            {
                "created_at" => AcademyEnrollmentListOrderBy.CreatedAt,
                "updated_at" => AcademyEnrollmentListOrderBy.UpdatedAt,
                _ => null,
            };
        }
    }
}