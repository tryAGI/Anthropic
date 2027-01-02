
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaAnalyticsSessionProjectActivityProjectStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Archived,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaAnalyticsSessionProjectActivityProjectStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAnalyticsSessionProjectActivityProjectStatus value)
        {
            return value switch
            {
                BetaAnalyticsSessionProjectActivityProjectStatus.Active => "active",
                BetaAnalyticsSessionProjectActivityProjectStatus.Archived => "archived",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAnalyticsSessionProjectActivityProjectStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => BetaAnalyticsSessionProjectActivityProjectStatus.Active,
                "archived" => BetaAnalyticsSessionProjectActivityProjectStatus.Archived,
                _ => null,
            };
        }
    }
}