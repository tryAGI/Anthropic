
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaRefusalStopDetailsResumptionVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AvailableOnOtherModel,
        /// <summary>
        ///
        /// </summary>
        Unavailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaRefusalStopDetailsResumptionVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaRefusalStopDetailsResumptionVariant1DiscriminatorType value)
        {
            return value switch
            {
                BetaRefusalStopDetailsResumptionVariant1DiscriminatorType.AvailableOnOtherModel => "available_on_other_model",
                BetaRefusalStopDetailsResumptionVariant1DiscriminatorType.Unavailable => "unavailable",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaRefusalStopDetailsResumptionVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "available_on_other_model" => BetaRefusalStopDetailsResumptionVariant1DiscriminatorType.AvailableOnOtherModel,
                "unavailable" => BetaRefusalStopDetailsResumptionVariant1DiscriminatorType.Unavailable,
                _ => null,
            };
        }
    }
}