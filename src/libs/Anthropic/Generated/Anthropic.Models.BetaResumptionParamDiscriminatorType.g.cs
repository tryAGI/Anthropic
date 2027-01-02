
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaResumptionParamDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Enabled,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaResumptionParamDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaResumptionParamDiscriminatorType value)
        {
            return value switch
            {
                BetaResumptionParamDiscriminatorType.Disabled => "disabled",
                BetaResumptionParamDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaResumptionParamDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => BetaResumptionParamDiscriminatorType.Disabled,
                "enabled" => BetaResumptionParamDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}