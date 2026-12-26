
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Memory tool identifier. `memory_list`, `memory_read` and `memory_search` read. `memory_write`, `memory_str_replace`, `memory_append` and `memory_delete` write.
    /// </summary>
    public enum BetaManagedAgentsMemoryToolName
    {
        /// <summary>
        ///
        /// </summary>
        MemoryAppend,
        /// <summary>
        ///
        /// </summary>
        MemoryDelete,
        /// <summary>
        ///
        /// </summary>
        MemoryList,
        /// <summary>
        ///
        /// </summary>
        MemoryRead,
        /// <summary>
        ///
        /// </summary>
        MemorySearch,
        /// <summary>
        ///
        /// </summary>
        MemoryStrReplace,
        /// <summary>
        ///
        /// </summary>
        MemoryWrite,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaManagedAgentsMemoryToolNameExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaManagedAgentsMemoryToolName value)
        {
            return value switch
            {
                BetaManagedAgentsMemoryToolName.MemoryAppend => "memory_append",
                BetaManagedAgentsMemoryToolName.MemoryDelete => "memory_delete",
                BetaManagedAgentsMemoryToolName.MemoryList => "memory_list",
                BetaManagedAgentsMemoryToolName.MemoryRead => "memory_read",
                BetaManagedAgentsMemoryToolName.MemorySearch => "memory_search",
                BetaManagedAgentsMemoryToolName.MemoryStrReplace => "memory_str_replace",
                BetaManagedAgentsMemoryToolName.MemoryWrite => "memory_write",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaManagedAgentsMemoryToolName? ToEnum(string value)
        {
            return value switch
            {
                "memory_append" => BetaManagedAgentsMemoryToolName.MemoryAppend,
                "memory_delete" => BetaManagedAgentsMemoryToolName.MemoryDelete,
                "memory_list" => BetaManagedAgentsMemoryToolName.MemoryList,
                "memory_read" => BetaManagedAgentsMemoryToolName.MemoryRead,
                "memory_search" => BetaManagedAgentsMemoryToolName.MemorySearch,
                "memory_str_replace" => BetaManagedAgentsMemoryToolName.MemoryStrReplace,
                "memory_write" => BetaManagedAgentsMemoryToolName.MemoryWrite,
                _ => null,
            };
        }
    }
}