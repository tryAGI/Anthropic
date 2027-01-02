
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaStopDetailsResumptionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Available,
        /// <summary>
        ///
        /// </summary>
        Unavailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaStopDetailsResumptionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaStopDetailsResumptionDiscriminatorType value)
        {
            return value switch
            {
                BetaStopDetailsResumptionDiscriminatorType.Available => "available",
                BetaStopDetailsResumptionDiscriminatorType.Unavailable => "unavailable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaStopDetailsResumptionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "available" => BetaStopDetailsResumptionDiscriminatorType.Available,
                "unavailable" => BetaStopDetailsResumptionDiscriminatorType.Unavailable,
                _ => null,
            };
        }
    }
}