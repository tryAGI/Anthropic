#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsCreateBedrockSessionAgentUnionParams : global::System.IEquatable<BetaManagedAgentsCreateBedrockSessionAgentUnionParams>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 { get; init; }
#else
        public string? BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1))]
#endif
        public bool IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1;
            return IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1() => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2))]
#endif
        public bool IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? value)
        {
            value = BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2;
            return IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 PickBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2() => BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCreateBedrockSessionAgentUnionParams(string value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParams((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(BetaManagedAgentsCreateBedrockSessionAgentUnionParams @this) => @this.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParams(string? value)
        {
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCreateBedrockSessionAgentUnionParams FromBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1(string? value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsCreateBedrockSessionAgentUnionParams(global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParams((global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?(BetaManagedAgentsCreateBedrockSessionAgentUnionParams @this) => @this.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParams(global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? value)
        {
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsCreateBedrockSessionAgentUnionParams FromBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? value) => new BetaManagedAgentsCreateBedrockSessionAgentUnionParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsCreateBedrockSessionAgentUnionParams(
            string? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1,
            global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2
            )
        {
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 = betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1;
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 = betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 as object ??
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1?.ToString() ??
            BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 && !IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 || !IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 && IsBetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?, TResult>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 is { } __value0 && betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 != null)
            {
                return betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1(__value0);
            }
            else if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 is { } __value1 && betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 != null)
            {
                return betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 is { } __value0)
            {
                betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1?.Invoke(__value0);
            }
            else if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 is { } __value1)
            {
                betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?>? betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1 is { } __value0)
            {
                betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1?.Invoke(__value0);
            }
            else if (BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2 is { } __value1)
            {
                betaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1,
                typeof(string),
                BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2,
                typeof(global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2),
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
        public bool Equals(BetaManagedAgentsCreateBedrockSessionAgentUnionParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1, other.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2?>.Default.Equals(BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2, other.BetaManagedAgentsCreateBedrockSessionAgentUnionParamsVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsCreateBedrockSessionAgentUnionParams obj1, BetaManagedAgentsCreateBedrockSessionAgentUnionParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsCreateBedrockSessionAgentUnionParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsCreateBedrockSessionAgentUnionParams obj1, BetaManagedAgentsCreateBedrockSessionAgentUnionParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsCreateBedrockSessionAgentUnionParams o && Equals(o);
        }
    }
}
