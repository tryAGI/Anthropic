
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        MemoryStore,
        /// <summary>
        ///
        /// </summary>
        S3Mount,
        /// <summary>
        ///
        /// </summary>
        S3Object,
        /// <summary>
        ///
        /// </summary>
        SandboxPath,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.MemoryStore => "memory_store",
                BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.S3Mount => "s3_mount",
                BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.S3Object => "s3_object",
                BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.SandboxPath => "sandbox_path",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "memory_store" => BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.MemoryStore,
                "s3_mount" => BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.S3Mount,
                "s3_object" => BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.S3Object,
                "sandbox_path" => BetaManagedAgentsBedrockSessionResourceParamsDiscriminatorType.SandboxPath,
                _ => null,
            };
        }
    }
}