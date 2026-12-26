#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockModelParams : global::System.IEquatable<BetaManagedAgentsBedrockModelParams>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? BetaManagedAgentsBedrockModelParamsVariant1 { get; init; }
#else
        public string? BetaManagedAgentsBedrockModelParamsVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaManagedAgentsBedrockModelParamsVariant1))]
#endif
        public bool IsBetaManagedAgentsBedrockModelParamsVariant1 => BetaManagedAgentsBedrockModelParamsVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaManagedAgentsBedrockModelParamsVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = BetaManagedAgentsBedrockModelParamsVariant1;
            return IsBetaManagedAgentsBedrockModelParamsVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickBetaManagedAgentsBedrockModelParamsVariant1() => BetaManagedAgentsBedrockModelParamsVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaManagedAgentsBedrockModelParamsVariant1' but the value was {ToString()}.");

        /// <summary>
        /// An object that defines additional configuration control over model use<br/>
        /// Example: {"id":"us.anthropic.claude-sonnet-5-5"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? Config { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? Config { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Config))]
#endif
        public bool IsConfig => Config != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickConfig(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? value)
        {
            value = Config;
            return IsConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockModelConfigParams PickConfig() => Config is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Config' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockModelParams(string value) => new BetaManagedAgentsBedrockModelParams((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(BetaManagedAgentsBedrockModelParams @this) => @this.BetaManagedAgentsBedrockModelParamsVariant1;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockModelParams(string? value)
        {
            BetaManagedAgentsBedrockModelParamsVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockModelParams FromBetaManagedAgentsBedrockModelParamsVariant1(string? value) => new BetaManagedAgentsBedrockModelParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockModelParams(global::Anthropic.BetaManagedAgentsBedrockModelConfigParams value) => new BetaManagedAgentsBedrockModelParams((global::Anthropic.BetaManagedAgentsBedrockModelConfigParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockModelConfigParams?(BetaManagedAgentsBedrockModelParams @this) => @this.Config;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockModelParams(global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? value)
        {
            Config = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockModelParams FromConfig(global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? value) => new BetaManagedAgentsBedrockModelParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockModelParams(
            string? betaManagedAgentsBedrockModelParamsVariant1,
            global::Anthropic.BetaManagedAgentsBedrockModelConfigParams? config
            )
        {
            BetaManagedAgentsBedrockModelParamsVariant1 = betaManagedAgentsBedrockModelParamsVariant1;
            Config = config;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Config as object ??
            BetaManagedAgentsBedrockModelParamsVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            BetaManagedAgentsBedrockModelParamsVariant1?.ToString() ??
            Config?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBetaManagedAgentsBedrockModelParamsVariant1 && !IsConfig || !IsBetaManagedAgentsBedrockModelParamsVariant1 && IsConfig;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? betaManagedAgentsBedrockModelParamsVariant1 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockModelConfigParams, TResult>? config = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockModelParamsVariant1 is { } __value0 && betaManagedAgentsBedrockModelParamsVariant1 != null)
            {
                return betaManagedAgentsBedrockModelParamsVariant1(__value0);
            }
            else if (Config is { } __value1 && config != null)
            {
                return config(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? betaManagedAgentsBedrockModelParamsVariant1 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockModelConfigParams>? config = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockModelParamsVariant1 is { } __value0)
            {
                betaManagedAgentsBedrockModelParamsVariant1?.Invoke(__value0);
            }
            else if (Config is { } __value1)
            {
                config?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? betaManagedAgentsBedrockModelParamsVariant1 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockModelConfigParams>? config = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockModelParamsVariant1 is { } __value0)
            {
                betaManagedAgentsBedrockModelParamsVariant1?.Invoke(__value0);
            }
            else if (Config is { } __value1)
            {
                config?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                BetaManagedAgentsBedrockModelParamsVariant1,
                typeof(string),
                Config,
                typeof(global::Anthropic.BetaManagedAgentsBedrockModelConfigParams),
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
        public bool Equals(BetaManagedAgentsBedrockModelParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(BetaManagedAgentsBedrockModelParamsVariant1, other.BetaManagedAgentsBedrockModelParamsVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockModelConfigParams?>.Default.Equals(Config, other.Config)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockModelParams obj1, BetaManagedAgentsBedrockModelParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockModelParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockModelParams obj1, BetaManagedAgentsBedrockModelParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockModelParams o && Equals(o);
        }
    }
}
