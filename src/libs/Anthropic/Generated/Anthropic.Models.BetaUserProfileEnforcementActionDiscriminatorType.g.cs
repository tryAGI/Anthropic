
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaUserProfileEnforcementActionDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Ban,
        /// <summary>
        ///
        /// </summary>
        Restriction,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileEnforcementActionDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileEnforcementActionDiscriminatorType value)
        {
            return value switch
            {
                BetaUserProfileEnforcementActionDiscriminatorType.Ban => "ban",
                BetaUserProfileEnforcementActionDiscriminatorType.Restriction => "restriction",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileEnforcementActionDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "ban" => BetaUserProfileEnforcementActionDiscriminatorType.Ban,
                "restriction" => BetaUserProfileEnforcementActionDiscriminatorType.Restriction,
                _ => null,
            };
        }
    }
}