
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum SpendLimitAutoRaiseRevertsToDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Amount,
        /// <summary>
        ///
        /// </summary>
        Inherited,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SpendLimitAutoRaiseRevertsToDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SpendLimitAutoRaiseRevertsToDiscriminatorType value)
        {
            return value switch
            {
                SpendLimitAutoRaiseRevertsToDiscriminatorType.Amount => "amount",
                SpendLimitAutoRaiseRevertsToDiscriminatorType.Inherited => "inherited",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SpendLimitAutoRaiseRevertsToDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "amount" => SpendLimitAutoRaiseRevertsToDiscriminatorType.Amount,
                "inherited" => SpendLimitAutoRaiseRevertsToDiscriminatorType.Inherited,
                _ => null,
            };
        }
    }
}