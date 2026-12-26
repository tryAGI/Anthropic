
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum AcademyEnrollmentActorDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        UserActor,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AcademyEnrollmentActorDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AcademyEnrollmentActorDiscriminatorType value)
        {
            return value switch
            {
                AcademyEnrollmentActorDiscriminatorType.UserActor => "user_actor",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AcademyEnrollmentActorDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "user_actor" => AcademyEnrollmentActorDiscriminatorType.UserActor,
                _ => null,
            };
        }
    }
}