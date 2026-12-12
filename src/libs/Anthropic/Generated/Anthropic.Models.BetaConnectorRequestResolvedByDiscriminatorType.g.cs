
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorRequestResolvedByDiscriminatorType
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
    public static class BetaConnectorRequestResolvedByDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRequestResolvedByDiscriminatorType value)
        {
            return value switch
            {
                BetaConnectorRequestResolvedByDiscriminatorType.ApiActor => "api_actor",
                BetaConnectorRequestResolvedByDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRequestResolvedByDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => BetaConnectorRequestResolvedByDiscriminatorType.ApiActor,
                "user_actor" => BetaConnectorRequestResolvedByDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}