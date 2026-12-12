
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A user profile's status in a program. Each program's `status` field says what the values mean there.
    /// </summary>
    public enum BetaUserProfileProgramStatus
    {
        /// <summary>
        /// The profile is in the program.
        /// </summary>
        Active,
        /// <summary>
        /// The profile is not in the program yet, and something is still awaited.
        /// </summary>
        Pending,
        /// <summary>
        /// The profile is not in the program and nothing is awaited: Anthropic has declined, or has withdrawn an earlier approval.
        /// </summary>
        Rejected,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileProgramStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileProgramStatus value)
        {
            return value switch
            {
                BetaUserProfileProgramStatus.Active => "active",
                BetaUserProfileProgramStatus.Pending => "pending",
                BetaUserProfileProgramStatus.Rejected => "rejected",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileProgramStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => BetaUserProfileProgramStatus.Active,
                "pending" => BetaUserProfileProgramStatus.Pending,
                "rejected" => BetaUserProfileProgramStatus.Rejected,
                _ => null,
            };
        }
    }
}