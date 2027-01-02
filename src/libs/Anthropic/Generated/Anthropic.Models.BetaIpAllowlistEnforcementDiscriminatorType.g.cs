
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaIpAllowlistEnforcementDiscriminatorType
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
    public static class BetaIpAllowlistEnforcementDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaIpAllowlistEnforcementDiscriminatorType value)
        {
            return value switch
            {
                BetaIpAllowlistEnforcementDiscriminatorType.Disabled => "disabled",
                BetaIpAllowlistEnforcementDiscriminatorType.Enabled => "enabled",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaIpAllowlistEnforcementDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "disabled" => BetaIpAllowlistEnforcementDiscriminatorType.Disabled,
                "enabled" => BetaIpAllowlistEnforcementDiscriminatorType.Enabled,
                _ => null,
            };
        }
    }
}