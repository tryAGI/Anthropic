
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `active` when the tier applies to the profile, otherwise `inactive`. The response does not say why a tier is `inactive`: it can be in review, declined, withdrawn, never applied for, or approved but not applied to this profile.
    /// </summary>
    public enum BetaUserProfileCyberTierStatus
    {
        /// <summary>
        /// it can be in review, declined, withdrawn, never applied for, or approved but not applied to this profile.
        /// </summary>
        Active,
        /// <summary>
        /// it can be in review, declined, withdrawn, never applied for, or approved but not applied to this profile.
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileCyberTierStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileCyberTierStatus value)
        {
            return value switch
            {
                BetaUserProfileCyberTierStatus.Active => "active",
                BetaUserProfileCyberTierStatus.Inactive => "inactive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileCyberTierStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => BetaUserProfileCyberTierStatus.Active,
                "inactive" => BetaUserProfileCyberTierStatus.Inactive,
                _ => null,
            };
        }
    }
}