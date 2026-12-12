
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Anthropic has no room for this External Storage at the moment. Contact your Anthropic account team.
    /// </summary>
    public sealed partial class BetaStorageCapacityReachedErrorDetails
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"storage_capacity_reached"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("error_code")]
        public string ErrorCode { get; set; } = "storage_capacity_reached";

        /// <summary>
        /// The request field at fault.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("field")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Field { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStorageCapacityReachedErrorDetails" /> class.
        /// </summary>
        /// <param name="field">
        /// The request field at fault.
        /// </param>
        /// <param name="errorCode"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaStorageCapacityReachedErrorDetails(
            string field,
            string errorCode = "storage_capacity_reached")
        {
            this.ErrorCode = errorCode;
            this.Field = field ?? throw new global::System.ArgumentNullException(nameof(field));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaStorageCapacityReachedErrorDetails" /> class.
        /// </summary>
        public BetaStorageCapacityReachedErrorDetails()
        {
        }

        /// <summary>
        /// Creates a new <see cref="BetaStorageCapacityReachedErrorDetails"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static BetaStorageCapacityReachedErrorDetails FromField(string field)
        {
            return new BetaStorageCapacityReachedErrorDetails
            {
                Field = field,
            };
        }

    }
}