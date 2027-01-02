
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public enum BetaConnectorRbacRoleSchemaGrantedVia
    {
        /// <summary>
        ///
        /// </summary>
        AllConnectors,
        /// <summary>
        ///
        /// </summary>
        Connector,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class BetaConnectorRbacRoleSchemaGrantedViaExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this BetaConnectorRbacRoleSchemaGrantedVia value)
        {
            return value switch
            {
                BetaConnectorRbacRoleSchemaGrantedVia.AllConnectors => "all_connectors",
                BetaConnectorRbacRoleSchemaGrantedVia.Connector => "connector",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static BetaConnectorRbacRoleSchemaGrantedVia? ToEnum(string value)
        {
            return value switch
            {
                "all_connectors" => BetaConnectorRbacRoleSchemaGrantedVia.AllConnectors,
                "connector" => BetaConnectorRbacRoleSchemaGrantedVia.Connector,
                _ => null,
            };
        }
    }
}