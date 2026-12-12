
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaUserProfilePolicyAttestationDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        List,
        /// <summary>
        ///
        /// </summary>
        Policy,
        /// <summary>
        ///
        /// </summary>
        Unspecified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaUserProfilePolicyAttestationDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaUserProfilePolicyAttestationDiscriminatorType value)
        {
            return value switch
            {
                BetaUserProfilePolicyAttestationDiscriminatorType.List => "list",
                BetaUserProfilePolicyAttestationDiscriminatorType.Policy => "policy",
                BetaUserProfilePolicyAttestationDiscriminatorType.Unspecified => "unspecified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaUserProfilePolicyAttestationDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "list" => BetaUserProfilePolicyAttestationDiscriminatorType.List,
                "policy" => BetaUserProfilePolicyAttestationDiscriminatorType.Policy,
                "unspecified" => BetaUserProfilePolicyAttestationDiscriminatorType.Unspecified,
                _ => null,
            };
        }
    }
}