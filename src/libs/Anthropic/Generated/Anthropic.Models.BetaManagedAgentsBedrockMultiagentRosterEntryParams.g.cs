#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// An entry in a multiagent roster: an agent ID string, a versioned agent reference, or `self`.
    /// </summary>
    public readonly partial struct BetaManagedAgentsBedrockMultiagentRosterEntryParams : global::System.IEquatable<BetaManagedAgentsBedrockMultiagentRosterEntryParams>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public string? BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 { get; init; }
#else
        public string? BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1))]
#endif
        public bool IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out string? value)
        {
            value = BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1;
            return IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1;
        }

        /// <summary>
        ///
        /// </summary>
        public string PickBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1() => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2))]
#endif
        public bool IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? value)
        {
            value = BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2;
            return IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 PickBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2() => BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntryParams(string value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParams((string?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator string?(BetaManagedAgentsBedrockMultiagentRosterEntryParams @this) => @this.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParams(string? value)
        {
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntryParams FromBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1(string? value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsBedrockMultiagentRosterEntryParams(global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParams((global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?(BetaManagedAgentsBedrockMultiagentRosterEntryParams @this) => @this.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParams(global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? value)
        {
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsBedrockMultiagentRosterEntryParams FromBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? value) => new BetaManagedAgentsBedrockMultiagentRosterEntryParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsBedrockMultiagentRosterEntryParams(
            string? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1,
            global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2
            )
        {
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 = betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1;
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 = betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 as object ??
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1?.ToString() ??
            BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 && !IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 || !IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 && IsBetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<string, TResult>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?, TResult>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 is { } __value0 && betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 != null)
            {
                return betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1(__value0);
            }
            else if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 is { } __value1 && betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 != null)
            {
                return betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<string>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 is { } __value0)
            {
                betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1?.Invoke(__value0);
            }
            else if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 is { } __value1)
            {
                betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<string>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?>? betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1 is { } __value0)
            {
                betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1?.Invoke(__value0);
            }
            else if (BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2 is { } __value1)
            {
                betaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1,
                typeof(string),
                BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2,
                typeof(global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2),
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
        public bool Equals(BetaManagedAgentsBedrockMultiagentRosterEntryParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<string?>.Default.Equals(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1, other.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant1) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2?>.Default.Equals(BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2, other.BetaManagedAgentsBedrockMultiagentRosterEntryParamsVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsBedrockMultiagentRosterEntryParams obj1, BetaManagedAgentsBedrockMultiagentRosterEntryParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsBedrockMultiagentRosterEntryParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsBedrockMultiagentRosterEntryParams obj1, BetaManagedAgentsBedrockMultiagentRosterEntryParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsBedrockMultiagentRosterEntryParams o && Equals(o);
        }
    }
}
