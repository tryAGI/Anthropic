
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Anthropic's enforcement status of this profile: `unrestricted`, `pending`, `restricted` or `banned`. More values may be added; read a value you do not recognize as `restricted`.
    /// </summary>
    public enum BetaUserProfileEnforcementStatus
    {
        /// <summary>
        /// `unrestricted`, `pending`, `restricted` or `banned`. More values may be added; read a value you do not recognize as `restricted`.
        /// </summary>
        Banned,
        /// <summary>
        /// `unrestricted`, `pending`, `restricted` or `banned`. More values may be added; read a value you do not recognize as `restricted`.
        /// </summary>
        Pending,
        /// <summary>
        /// `unrestricted`, `pending`, `restricted` or `banned`. More values may be added; read a value you do not recognize as `restricted`.
        /// </summary>
        Restricted,
        /// <summary>
        /// `unrestricted`, `pending`, `restricted` or `banned`. More values may be added; read a value you do not recognize as `restricted`.
        /// </summary>
        Unrestricted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileEnforcementStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileEnforcementStatus value)
        {
            return value switch
            {
                BetaUserProfileEnforcementStatus.Banned => "banned",
                BetaUserProfileEnforcementStatus.Pending => "pending",
                BetaUserProfileEnforcementStatus.Restricted => "restricted",
                BetaUserProfileEnforcementStatus.Unrestricted => "unrestricted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileEnforcementStatus? ToEnum(string value)
        {
            return value switch
            {
                "banned" => BetaUserProfileEnforcementStatus.Banned,
                "pending" => BetaUserProfileEnforcementStatus.Pending,
                "restricted" => BetaUserProfileEnforcementStatus.Restricted,
                "unrestricted" => BetaUserProfileEnforcementStatus.Unrestricted,
                _ => null,
            };
        }
    }
}