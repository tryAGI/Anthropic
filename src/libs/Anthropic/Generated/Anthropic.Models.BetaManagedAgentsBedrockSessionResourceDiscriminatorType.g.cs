
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaManagedAgentsBedrockSessionResourceDiscriminatorType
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
    public static class BetaManagedAgentsBedrockSessionResourceDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsBedrockSessionResourceDiscriminatorType value)
        {
            return value switch
            {
                BetaManagedAgentsBedrockSessionResourceDiscriminatorType.MemoryStore => "memory_store",
                BetaManagedAgentsBedrockSessionResourceDiscriminatorType.S3Mount => "s3_mount",
                BetaManagedAgentsBedrockSessionResourceDiscriminatorType.S3Object => "s3_object",
                BetaManagedAgentsBedrockSessionResourceDiscriminatorType.SandboxPath => "sandbox_path",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsBedrockSessionResourceDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "memory_store" => BetaManagedAgentsBedrockSessionResourceDiscriminatorType.MemoryStore,
                "s3_mount" => BetaManagedAgentsBedrockSessionResourceDiscriminatorType.S3Mount,
                "s3_object" => BetaManagedAgentsBedrockSessionResourceDiscriminatorType.S3Object,
                "sandbox_path" => BetaManagedAgentsBedrockSessionResourceDiscriminatorType.SandboxPath,
                _ => null,
            };
        }
    }
}