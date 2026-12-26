
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The most a member may choose for the tool: `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
    /// </summary>
    public enum BetaConnectorToolPolicySchemaMaxPermission
    {
        /// <summary>
        /// `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
        /// </summary>
        Allow,
        /// <summary>
        /// `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
        /// </summary>
        Ask,
        /// <summary>
        /// `allow` (Claude calls it without asking), `ask` (the member approves each call) or `blocked` (the tool cannot be used).
        /// </summary>
        Blocked,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorToolPolicySchemaMaxPermissionExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorToolPolicySchemaMaxPermission value)
        {
            return value switch
            {
                BetaConnectorToolPolicySchemaMaxPermission.Allow => "allow",
                BetaConnectorToolPolicySchemaMaxPermission.Ask => "ask",
                BetaConnectorToolPolicySchemaMaxPermission.Blocked => "blocked",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorToolPolicySchemaMaxPermission? ToEnum(string value)
        {
            return value switch
            {
                "allow" => BetaConnectorToolPolicySchemaMaxPermission.Allow,
                "ask" => BetaConnectorToolPolicySchemaMaxPermission.Ask,
                "blocked" => BetaConnectorToolPolicySchemaMaxPermission.Blocked,
                _ => null,
            };
        }
    }
}