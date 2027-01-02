
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaUserProfilePolicyAttestationParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        List,
        /// <summary>
        ///
        /// </summary>
        Policy,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfilePolicyAttestationParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfilePolicyAttestationParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaUserProfilePolicyAttestationParamsDiscriminatorType.List => "list",
                BetaUserProfilePolicyAttestationParamsDiscriminatorType.Policy => "policy",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfilePolicyAttestationParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "list" => BetaUserProfilePolicyAttestationParamsDiscriminatorType.List,
                "policy" => BetaUserProfilePolicyAttestationParamsDiscriminatorType.Policy,
                _ => null,
            };
        }
    }
}