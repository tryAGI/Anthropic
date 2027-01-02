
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
        IamUserActor,
        /// <summary>
        ///
        /// </summary>
        PersonActor,
        /// <summary>
        ///
        /// </summary>
        RoleActor,
        /// <summary>
        ///
        /// </summary>
        RootUserActor,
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
                BetaManagedAgentsCallerIdentityDiscriminatorType.IamUserActor => "iam_user_actor",
                BetaManagedAgentsCallerIdentityDiscriminatorType.PersonActor => "person_actor",
                BetaManagedAgentsCallerIdentityDiscriminatorType.RoleActor => "role_actor",
                BetaManagedAgentsCallerIdentityDiscriminatorType.RootUserActor => "root_user_actor",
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
                "iam_user_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.IamUserActor,
                "person_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.PersonActor,
                "role_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.RoleActor,
                "root_user_actor" => BetaManagedAgentsCallerIdentityDiscriminatorType.RootUserActor,
                _ => null,
            };
        }
    }
}