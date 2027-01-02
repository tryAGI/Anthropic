
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// `active` when Anthropic has approved the entity the profile represents to use the feature, otherwise `inactive`. `active` does not mean that the feature is set up or switched on, which is a separate step.
    /// </summary>
    public enum BetaUserProfileEfsFeatureStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Inactive,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileEfsFeatureStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileEfsFeatureStatus value)
        {
            return value switch
            {
                BetaUserProfileEfsFeatureStatus.Active => "active",
                BetaUserProfileEfsFeatureStatus.Inactive => "inactive",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileEfsFeatureStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => BetaUserProfileEfsFeatureStatus.Active,
                "inactive" => BetaUserProfileEfsFeatureStatus.Inactive,
                _ => null,
            };
        }
    }
}