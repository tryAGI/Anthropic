
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaPluginActorDiscriminatorType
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
    public static class BetaPluginActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaPluginActorDiscriminatorType value)
        {
            return value switch
            {
                BetaPluginActorDiscriminatorType.ApiActor => "api_actor",
                BetaPluginActorDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaPluginActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => BetaPluginActorDiscriminatorType.ApiActor,
                "user_actor" => BetaPluginActorDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}