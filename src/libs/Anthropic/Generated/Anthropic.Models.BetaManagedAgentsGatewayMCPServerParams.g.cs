#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// MCP server connection through a gateway.
    /// </summary>
    public readonly partial struct BetaManagedAgentsGatewayMCPServerParams : global::System.IEquatable<BetaManagedAgentsGatewayMCPServerParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// MCP server connection through an Amazon Bedrock AgentCore gateway.<br/>
        /// Example: {"type":"aws_agentcore_gateway","name":"example-mcp","gateway_arn":"arn:aws:bedrock-agentcore:us-east-1:111122223333:gateway/example-gateway-a1b2c3d4e5"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? AwsAgentcoreGateway { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? AwsAgentcoreGateway { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AwsAgentcoreGateway))]
#endif
        public bool IsAwsAgentcoreGateway => AwsAgentcoreGateway != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAwsAgentcoreGateway(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? value)
        {
            value = AwsAgentcoreGateway;
            return IsAwsAgentcoreGateway;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams PickAwsAgentcoreGateway() => AwsAgentcoreGateway is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AwsAgentcoreGateway' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsGatewayMCPServerParams(global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams value) => new BetaManagedAgentsGatewayMCPServerParams((global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams?(BetaManagedAgentsGatewayMCPServerParams @this) => @this.AwsAgentcoreGateway;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsGatewayMCPServerParams(global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? value)
        {
            AwsAgentcoreGateway = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsGatewayMCPServerParams FromAwsAgentcoreGateway(global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? value) => new BetaManagedAgentsGatewayMCPServerParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsGatewayMCPServerParams(
            global::Anthropic.BetaManagedAgentsGatewayMCPServerParamsDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams? awsAgentcoreGateway
            )
        {
            Type = type;

            AwsAgentcoreGateway = awsAgentcoreGateway;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AwsAgentcoreGateway as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            AwsAgentcoreGateway?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAwsAgentcoreGateway;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams, TResult>? awsAgentcoreGateway = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsAgentcoreGateway is { } __value0 && awsAgentcoreGateway != null)
            {
                return awsAgentcoreGateway(__value0);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams>? awsAgentcoreGateway = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsAgentcoreGateway is { } __value0)
            {
                awsAgentcoreGateway?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams>? awsAgentcoreGateway = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (AwsAgentcoreGateway is { } __value0)
            {
                awsAgentcoreGateway?.Invoke(__value0);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                AwsAgentcoreGateway,
                typeof(global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(BetaManagedAgentsGatewayMCPServerParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsAwsAgentCoreGatewayMCPServerParams?>.Default.Equals(AwsAgentcoreGateway, other.AwsAgentcoreGateway)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsGatewayMCPServerParams obj1, BetaManagedAgentsGatewayMCPServerParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsGatewayMCPServerParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsGatewayMCPServerParams obj1, BetaManagedAgentsGatewayMCPServerParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsGatewayMCPServerParams o && Equals(o);
        }
    }
}
