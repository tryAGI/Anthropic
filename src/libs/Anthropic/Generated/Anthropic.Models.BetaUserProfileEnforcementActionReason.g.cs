
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Why Anthropic placed this enforcement action: `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
    /// </summary>
    public enum BetaUserProfileEnforcementActionReason
    {
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        AccountCompromise,
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        FraudOrAbuse,
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        HighHarm,
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        Unspecified,
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        UnsupportedRegion,
        /// <summary>
        /// `unsupported_region`, `fraud_or_abuse`, `high_harm`, `usage_policy_violation`, `account_compromise` or `unspecified`. More values may be added; read a value you do not recognize as `unspecified`.
        /// </summary>
        UsagePolicyViolation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfileEnforcementActionReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfileEnforcementActionReason value)
        {
            return value switch
            {
                BetaUserProfileEnforcementActionReason.AccountCompromise => "account_compromise",
                BetaUserProfileEnforcementActionReason.FraudOrAbuse => "fraud_or_abuse",
                BetaUserProfileEnforcementActionReason.HighHarm => "high_harm",
                BetaUserProfileEnforcementActionReason.Unspecified => "unspecified",
                BetaUserProfileEnforcementActionReason.UnsupportedRegion => "unsupported_region",
                BetaUserProfileEnforcementActionReason.UsagePolicyViolation => "usage_policy_violation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfileEnforcementActionReason? ToEnum(string value)
        {
            return value switch
            {
                "account_compromise" => BetaUserProfileEnforcementActionReason.AccountCompromise,
                "fraud_or_abuse" => BetaUserProfileEnforcementActionReason.FraudOrAbuse,
                "high_harm" => BetaUserProfileEnforcementActionReason.HighHarm,
                "unspecified" => BetaUserProfileEnforcementActionReason.Unspecified,
                "unsupported_region" => BetaUserProfileEnforcementActionReason.UnsupportedRegion,
                "usage_policy_violation" => BetaUserProfileEnforcementActionReason.UsagePolicyViolation,
                _ => null,
            };
        }
    }
}