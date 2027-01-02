#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// What the revert does: restore the member's earlier per-user amount, or remove this limit so an inherited one applies again.
    /// </summary>
    public readonly partial struct SpendLimitAutoRaiseRevertsTo : global::System.IEquatable<SpendLimitAutoRaiseRevertsTo>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminatorType? Type { get; }

        /// <summary>
        /// The member had a per-user limit before the raise. The revert restores<br/>
        /// this amount.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? Amount { get; init; }
#else
        public global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? Amount { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Amount))]
#endif
        public bool IsAmount => Amount != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAmount(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? value)
        {
            value = Amount;
            return IsAmount;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitAutoRaiseRevertsToAmount PickAmount() => Amount is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Amount' but the value was {ToString()}.");

        /// <summary>
        /// The member had no per-user limit for this period before the raise. The<br/>
        /// revert removes this limit, and any inherited limit applies again.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? Inherited { get; init; }
#else
        public global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? Inherited { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Inherited))]
#endif
        public bool IsInherited => Inherited != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInherited(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? value)
        {
            value = Inherited;
            return IsInherited;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.SpendLimitAutoRaiseRevertsToInherited PickInherited() => Inherited is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Inherited' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpendLimitAutoRaiseRevertsTo(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount value) => new SpendLimitAutoRaiseRevertsTo((global::Anthropic.SpendLimitAutoRaiseRevertsToAmount?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.SpendLimitAutoRaiseRevertsToAmount?(SpendLimitAutoRaiseRevertsTo @this) => @this.Amount;

        /// <summary>
        ///
        /// </summary>
        public SpendLimitAutoRaiseRevertsTo(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? value)
        {
            Amount = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpendLimitAutoRaiseRevertsTo FromAmount(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? value) => new SpendLimitAutoRaiseRevertsTo(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpendLimitAutoRaiseRevertsTo(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited value) => new SpendLimitAutoRaiseRevertsTo((global::Anthropic.SpendLimitAutoRaiseRevertsToInherited?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.SpendLimitAutoRaiseRevertsToInherited?(SpendLimitAutoRaiseRevertsTo @this) => @this.Inherited;

        /// <summary>
        ///
        /// </summary>
        public SpendLimitAutoRaiseRevertsTo(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? value)
        {
            Inherited = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpendLimitAutoRaiseRevertsTo FromInherited(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? value) => new SpendLimitAutoRaiseRevertsTo(value);

        /// <summary>
        ///
        /// </summary>
        public SpendLimitAutoRaiseRevertsTo(
            global::Anthropic.SpendLimitAutoRaiseRevertsToDiscriminatorType? type,
            global::Anthropic.SpendLimitAutoRaiseRevertsToAmount? amount,
            global::Anthropic.SpendLimitAutoRaiseRevertsToInherited? inherited
            )
        {
            Type = type;

            Amount = amount;
            Inherited = inherited;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Inherited as object ??
            Amount as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Amount?.ToString() ??
            Inherited?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAmount && !IsInherited || !IsAmount && IsInherited;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount, TResult>? amount = null,
            global::System.Func<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited, TResult>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0 && amount != null)
            {
                return amount(__value0);
            }
            else if (Inherited is { } __value1 && inherited != null)
            {
                return inherited(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount>? amount = null,

            global::System.Action<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0)
            {
                amount?.Invoke(__value0);
            }
            else if (Inherited is { } __value1)
            {
                inherited?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount>? amount = null,
            global::System.Action<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited>? inherited = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Amount is { } __value0)
            {
                amount?.Invoke(__value0);
            }
            else if (Inherited is { } __value1)
            {
                inherited?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Amount,
                typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToAmount),
                Inherited,
                typeof(global::Anthropic.SpendLimitAutoRaiseRevertsToInherited),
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
        public bool Equals(SpendLimitAutoRaiseRevertsTo other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.SpendLimitAutoRaiseRevertsToAmount?>.Default.Equals(Amount, other.Amount) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.SpendLimitAutoRaiseRevertsToInherited?>.Default.Equals(Inherited, other.Inherited)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SpendLimitAutoRaiseRevertsTo obj1, SpendLimitAutoRaiseRevertsTo obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SpendLimitAutoRaiseRevertsTo>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpendLimitAutoRaiseRevertsTo obj1, SpendLimitAutoRaiseRevertsTo obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpendLimitAutoRaiseRevertsTo o && Equals(o);
        }
    }
}
