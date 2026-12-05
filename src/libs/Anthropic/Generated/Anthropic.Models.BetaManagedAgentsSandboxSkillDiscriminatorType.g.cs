
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsSandboxSkillDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        S3Mount,
        /// <summary>
        ///
        /// </summary>
        SandboxPath,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsSandboxSkillDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsSandboxSkillDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsSandboxSkillDiscriminatorType.S3Mount => "s3_mount",
                BetaManagedAgentsSandboxSkillDiscriminatorType.SandboxPath => "sandbox_path",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsSandboxSkillDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "s3_mount" => BetaManagedAgentsSandboxSkillDiscriminatorType.S3Mount,
                "sandbox_path" => BetaManagedAgentsSandboxSkillDiscriminatorType.SandboxPath,
                _ => null,
            };
        }
    }
}