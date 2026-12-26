
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Default Value: created_at
    /// </summary>
    public enum BetaAcademyEnrollmentListOrderBy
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
    public static class BetaAcademyEnrollmentListOrderByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAcademyEnrollmentListOrderBy value)
        {
            return value switch
            {
                BetaAcademyEnrollmentListOrderBy.CreatedAt => "created_at",
                BetaAcademyEnrollmentListOrderBy.UpdatedAt => "updated_at",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAcademyEnrollmentListOrderBy? ToEnum(string value)
        {
            return value switch
            {
                "created_at" => BetaAcademyEnrollmentListOrderBy.CreatedAt,
                "updated_at" => BetaAcademyEnrollmentListOrderBy.UpdatedAt,
                _ => null,
            };
        }
    }
}