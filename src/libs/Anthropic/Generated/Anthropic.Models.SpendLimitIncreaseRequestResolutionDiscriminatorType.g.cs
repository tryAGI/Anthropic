
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum SpendLimitIncreaseRequestResolutionDiscriminatorType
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
    public static class SpendLimitIncreaseRequestResolutionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpendLimitIncreaseRequestResolutionDiscriminatorType value)
        {
            return value switch
            {
                SpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval => "auto_approval",
                SpendLimitIncreaseRequestResolutionDiscriminatorType.Decision => "decision",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpendLimitIncreaseRequestResolutionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "auto_approval" => SpendLimitIncreaseRequestResolutionDiscriminatorType.AutoApproval,
                "decision" => SpendLimitIncreaseRequestResolutionDiscriminatorType.Decision,
                _ => null,
            };
        }
    }
}