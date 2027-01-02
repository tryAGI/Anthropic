
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Default Value: desc
    /// </summary>
    public enum AcademyEnrollmentListOrder
    {
        /// <summary>
        ///
        /// </summary>
        Asc,
        /// <summary>
        ///
        /// </summary>
        Desc,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AcademyEnrollmentListOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AcademyEnrollmentListOrder value)
        {
            return value switch
            {
                AcademyEnrollmentListOrder.Asc => "asc",
                AcademyEnrollmentListOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AcademyEnrollmentListOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => AcademyEnrollmentListOrder.Asc,
                "desc" => AcademyEnrollmentListOrder.Desc,
                _ => null,
            };
        }
    }
}