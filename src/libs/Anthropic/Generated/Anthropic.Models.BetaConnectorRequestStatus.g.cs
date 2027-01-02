
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorRequestStatus
    {
        /// <summary>
        ///
        /// </summary>
        Approved,
        /// <summary>
        ///
        /// </summary>
        Denied,
        /// <summary>
        ///
        /// </summary>
        Pending,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorRequestStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRequestStatus value)
        {
            return value switch
            {
                BetaConnectorRequestStatus.Approved => "approved",
                BetaConnectorRequestStatus.Denied => "denied",
                BetaConnectorRequestStatus.Pending => "pending",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRequestStatus? ToEnum(string value)
        {
            return value switch
            {
                "approved" => BetaConnectorRequestStatus.Approved,
                "denied" => BetaConnectorRequestStatus.Denied,
                "pending" => BetaConnectorRequestStatus.Pending,
                _ => null,
            };
        }
    }
}