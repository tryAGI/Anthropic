
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum PluginActorDiscriminatorType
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
    public static class PluginActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PluginActorDiscriminatorType value)
        {
            return value switch
            {
                PluginActorDiscriminatorType.ApiActor => "api_actor",
                PluginActorDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PluginActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => PluginActorDiscriminatorType.ApiActor,
                "user_actor" => PluginActorDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}