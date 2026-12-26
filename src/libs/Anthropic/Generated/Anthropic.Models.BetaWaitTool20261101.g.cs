
#nullable enable

namespace Anthropic
{
    /// <summary>
    /// The tool that the model calls when it has nothing to do until a running<br/>
    /// tool call has a result.<br/>
    /// Declare it from the first request of a conversation, so that `tools` does not<br/>
    /// change midway. A request must declare it once `messages` holds a `tool_result`<br/>
    /// whose `status` is `running`, or a later result for the same call.<br/>
    /// The API does not wait. After a `wait` call, send your next request when a<br/>
    /// result is ready, or when any `timeout_seconds` in the `wait` call's input or<br/>
    /// your `max_wait_seconds` has passed. In that request, answer the `wait` call<br/>
    /// with a `tool_result` of its own, and send each ready result as a `tool_result`<br/>
    /// with the `tool_use_id` of the call that it belongs to.
    /// </summary>
    public sealed partial class BetaWaitTool20261101
    {
        /// <summary>
        /// Create a cache control breakpoint at this content block.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cache_control")]
        public global::Anthropic.CacheControlVariant117? CacheControl { get; set; }

        /// <summary>
        /// The longest that one wait may last, in seconds. The model is told this limit. The API does not enforce it, so your code must end the wait.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_wait_seconds")]
        public int? MaxWaitSeconds { get; set; }

        /// <summary>
        /// Name of the tool.<br/>
        /// This is how the tool will be called by the model and in `tool_use` blocks.
        /// </summary>
        /// <default>"wait"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = "wait";

        /// <summary>
        ///
        /// </summary>
        /// <default>"wait_20261101"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "wait_20261101";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWaitTool20261101" /> class.
        /// </summary>
        /// <param name="cacheControl">
        /// Create a cache control breakpoint at this content block.
        /// </param>
        /// <param name="maxWaitSeconds">
        /// The longest that one wait may last, in seconds. The model is told this limit. The API does not enforce it, so your code must end the wait.
        /// </param>
        /// <param name="name">
        /// Name of the tool.<br/>
        /// This is how the tool will be called by the model and in `tool_use` blocks.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BetaWaitTool20261101(
            global::Anthropic.CacheControlVariant117? cacheControl,
            int? maxWaitSeconds,
            string name = "wait",
            string type = "wait_20261101")
        {
            this.CacheControl = cacheControl;
            this.MaxWaitSeconds = maxWaitSeconds;
            this.Name = name;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BetaWaitTool20261101" /> class.
        /// </summary>
        public BetaWaitTool20261101()
        {
        }

    }
}