
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsSandboxSkillParamsDiscriminatorType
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
    public static class BetaManagedAgentsSandboxSkillParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsSandboxSkillParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsSandboxSkillParamsDiscriminatorType.S3Mount => "s3_mount",
                BetaManagedAgentsSandboxSkillParamsDiscriminatorType.SandboxPath => "sandbox_path",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsSandboxSkillParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "s3_mount" => BetaManagedAgentsSandboxSkillParamsDiscriminatorType.S3Mount,
                "sandbox_path" => BetaManagedAgentsSandboxSkillParamsDiscriminatorType.SandboxPath,
                _ => null,
            };
        }
    }
}