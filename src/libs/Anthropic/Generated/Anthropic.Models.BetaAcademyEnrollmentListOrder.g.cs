
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Default Value: desc
    /// </summary>
    public enum BetaAcademyEnrollmentListOrder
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
    public static class BetaAcademyEnrollmentListOrderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAcademyEnrollmentListOrder value)
        {
            return value switch
            {
                BetaAcademyEnrollmentListOrder.Asc => "asc",
                BetaAcademyEnrollmentListOrder.Desc => "desc",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAcademyEnrollmentListOrder? ToEnum(string value)
        {
            return value switch
            {
                "asc" => BetaAcademyEnrollmentListOrder.Asc,
                "desc" => BetaAcademyEnrollmentListOrder.Desc,
                _ => null,
            };
        }
    }
}