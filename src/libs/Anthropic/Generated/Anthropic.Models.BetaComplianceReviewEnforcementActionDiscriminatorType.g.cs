
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaComplianceReviewEnforcementActionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Refusal,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaComplianceReviewEnforcementActionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaComplianceReviewEnforcementActionDiscriminatorType value)
        {
            return value switch
            {
                BetaComplianceReviewEnforcementActionDiscriminatorType.Refusal => "refusal",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaComplianceReviewEnforcementActionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "refusal" => BetaComplianceReviewEnforcementActionDiscriminatorType.Refusal,
                _ => null,
            };
        }
    }
}