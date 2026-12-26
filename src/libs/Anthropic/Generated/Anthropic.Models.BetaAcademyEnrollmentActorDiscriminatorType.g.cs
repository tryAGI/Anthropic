
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaAcademyEnrollmentActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        UserActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaAcademyEnrollmentActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaAcademyEnrollmentActorDiscriminatorType value)
        {
            return value switch
            {
                BetaAcademyEnrollmentActorDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaAcademyEnrollmentActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "user_actor" => BetaAcademyEnrollmentActorDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}