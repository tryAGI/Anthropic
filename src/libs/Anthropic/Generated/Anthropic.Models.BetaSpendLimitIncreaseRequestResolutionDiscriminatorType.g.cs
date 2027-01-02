
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaSpendLimitIncreaseRequestResolutionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        AutoApproval,
        /// <summary>
        ///
        /// </summary>
        Decision,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaSpendLimitIncreaseRequestResolutionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaSpendLimitIncreaseRequestResolutionDiscriminatorType value)
        {
            return value switch
            {
                BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval => "auto_approval",
                BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.Decision => "decision",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaSpendLimitIncreaseRequestResolutionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "auto_approval" => BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval,
                "decision" => BetaSpendLimitIncreaseRequestResolutionDiscriminatorType.Decision,
                _ => null,
            };
        }
    }
}