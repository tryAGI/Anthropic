
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorSchemaCreatedByVariant1DiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        ApiActor,
        /// <summary>
        ///
        /// </summary>
        SystemActor,
        /// <summary>
        ///
        /// </summary>
        UserActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorSchemaCreatedByVariant1DiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorSchemaCreatedByVariant1DiscriminatorType value)
        {
            return value switch
            {
                BetaConnectorSchemaCreatedByVariant1DiscriminatorType.ApiActor => "api_actor",
                BetaConnectorSchemaCreatedByVariant1DiscriminatorType.SystemActor => "system_actor",
                BetaConnectorSchemaCreatedByVariant1DiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorSchemaCreatedByVariant1DiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "api_actor" => BetaConnectorSchemaCreatedByVariant1DiscriminatorType.ApiActor,
                "system_actor" => BetaConnectorSchemaCreatedByVariant1DiscriminatorType.SystemActor,
                "user_actor" => BetaConnectorSchemaCreatedByVariant1DiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}