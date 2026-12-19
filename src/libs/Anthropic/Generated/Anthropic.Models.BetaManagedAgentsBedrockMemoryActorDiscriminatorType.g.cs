
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockMemoryActorDiscriminatorType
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
        /// <summary>
        ///
        /// </summary>
        SessionActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockMemoryActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockMemoryActorDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockMemoryActorDiscriminatorType.IamUserActor => "iam_user_actor",
                BetaManagedAgentsBedrockMemoryActorDiscriminatorType.PersonActor => "person_actor",
                BetaManagedAgentsBedrockMemoryActorDiscriminatorType.RoleActor => "role_actor",
                BetaManagedAgentsBedrockMemoryActorDiscriminatorType.RootUserActor => "root_user_actor",
                BetaManagedAgentsBedrockMemoryActorDiscriminatorType.SessionActor => "session_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockMemoryActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "iam_user_actor" => BetaManagedAgentsBedrockMemoryActorDiscriminatorType.IamUserActor,
                "person_actor" => BetaManagedAgentsBedrockMemoryActorDiscriminatorType.PersonActor,
                "role_actor" => BetaManagedAgentsBedrockMemoryActorDiscriminatorType.RoleActor,
                "root_user_actor" => BetaManagedAgentsBedrockMemoryActorDiscriminatorType.RootUserActor,
                "session_actor" => BetaManagedAgentsBedrockMemoryActorDiscriminatorType.SessionActor,
                _ => null,
            };
        }
    }
}