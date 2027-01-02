
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A dimension to group project activity by.
    /// </summary>
    public enum BetaAnalyticsSessionProjectGroupBy
    {
        /// <summary>
        ///
        /// </summary>
        RbacGroupId,
        /// <summary>
        ///
        /// </summary>
        UserId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaAnalyticsSessionProjectGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAnalyticsSessionProjectGroupBy value)
        {
            return value switch
            {
                BetaAnalyticsSessionProjectGroupBy.RbacGroupId => "rbac_group_id",
                BetaAnalyticsSessionProjectGroupBy.UserId => "user_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAnalyticsSessionProjectGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "rbac_group_id" => BetaAnalyticsSessionProjectGroupBy.RbacGroupId,
                "user_id" => BetaAnalyticsSessionProjectGroupBy.UserId,
                _ => null,
            };
        }
    }
}