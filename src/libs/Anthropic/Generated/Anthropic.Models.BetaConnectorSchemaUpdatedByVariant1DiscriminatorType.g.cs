
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorSchemaUpdatedByVariant1DiscriminatorType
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
    public static class BetaConnectorSchemaUpdatedByVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorSchemaUpdatedByVariant1DiscriminatorType value)
        {
            return value switch
            {
                BetaConnectorSchemaUpdatedByVariant1DiscriminatorType.ApiActor => "api_actor",
                BetaConnectorSchemaUpdatedByVariant1DiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorSchemaUpdatedByVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => BetaConnectorSchemaUpdatedByVariant1DiscriminatorType.ApiActor,
                "user_actor" => BetaConnectorSchemaUpdatedByVariant1DiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}