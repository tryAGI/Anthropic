
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsCallerIdentityDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        PersonActor,
        /// <summary>
        ///
        /// </summary>
        RoleActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsCallerIdentityDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsCallerIdentityDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsCallerIdentityDiscriminatorType.PersonActor => "person_actor",
                BetaManagedAgentsCallerIdentityDiscriminatorType.RoleActor => "role_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsCallerIdentityDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "person_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.PersonActor,
                "role_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.RoleActor,
                _ => null,
            };
        }
    }
}