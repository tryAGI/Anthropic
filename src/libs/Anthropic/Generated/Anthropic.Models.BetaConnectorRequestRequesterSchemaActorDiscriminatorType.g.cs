
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorRequestRequesterSchemaActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApiActor,
        /// <summary>
        ///
        /// </summary>
        UserActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorRequestRequesterSchemaActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRequestRequesterSchemaActorDiscriminatorType value)
        {
            return value switch
            {
                BetaConnectorRequestRequesterSchemaActorDiscriminatorType.ApiActor => "api_actor",
                BetaConnectorRequestRequesterSchemaActorDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRequestRequesterSchemaActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => BetaConnectorRequestRequesterSchemaActorDiscriminatorType.ApiActor,
                "user_actor" => BetaConnectorRequestRequesterSchemaActorDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}