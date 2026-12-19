#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// How the request was resolved: `auto_approval` when it was approved automatically under the organization's auto-approval setting, and `decision` for every other resolution (an approve or deny call to this API, an admin's action in claude.ai, or an action by Anthropic).
    /// </summary>
    public readonly partial struct BetaSpendLimitIncreaseRequestResolution : global::System.IEquatable<BetaSpendLimitIncreaseRequestResolution>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminatorType? Type { get; }

        /// <summary>
        /// The request was resolved in some way other than automatic approval: an<br/>
        /// approve or deny call to this API, an admin's action in claude.ai, or an<br/>
        /// action by Anthropic.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? Decision { get; init; }
#else
        public global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? Decision { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Decision))]
#endif
        public bool IsDecision => Decision != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickDecision(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? value)
        {
            value = Decision;
            return IsDecision;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution PickDecision() => Decision is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Decision' but the value was {ToString()}.");

        /// <summary>
        /// The request was approved automatically under the organization's<br/>
        /// auto-approval setting. The member's per-user limit for the request's<br/>
        /// `period` was raised by a fixed amount for the rest of that period. While<br/>
        /// the raise is in place, that limit's `auto_raise` field says when it<br/>
        /// expires.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? AutoApproval { get; init; }
#else
        public global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? AutoApproval { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(AutoApproval))]
#endif
        public bool IsAutoApproval => AutoApproval != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAutoApproval(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? value)
        {
            value = AutoApproval;
            return IsAutoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution PickAutoApproval() => AutoApproval is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'AutoApproval' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaSpendLimitIncreaseRequestResolution(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution value) => new BetaSpendLimitIncreaseRequestResolution((global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution?(BetaSpendLimitIncreaseRequestResolution @this) => @this.Decision;

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitIncreaseRequestResolution(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? value)
        {
            Decision = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaSpendLimitIncreaseRequestResolution FromDecision(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? value) => new BetaSpendLimitIncreaseRequestResolution(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaSpendLimitIncreaseRequestResolution(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution value) => new BetaSpendLimitIncreaseRequestResolution((global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution?(BetaSpendLimitIncreaseRequestResolution @this) => @this.AutoApproval;

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitIncreaseRequestResolution(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? value)
        {
            AutoApproval = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaSpendLimitIncreaseRequestResolution FromAutoApproval(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? value) => new BetaSpendLimitIncreaseRequestResolution(value);

        /// <summary>
        ///
        /// </summary>
        public BetaSpendLimitIncreaseRequestResolution(
            global::Anthropic.BetaSpendLimitIncreaseRequestResolutionDiscriminatorType? type,
            global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution? decision,
            global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution? autoApproval
            )
        {
            Type = type;

            Decision = decision;
            AutoApproval = autoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            AutoApproval as object ??
            Decision as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Decision?.ToString() ??
            AutoApproval?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsDecision && !IsAutoApproval || !IsDecision && IsAutoApproval;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution, TResult>? decision = null,
            global::System.Func<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution, TResult>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0 && decision != null)
            {
                return decision(__value0);
            }
            else if (AutoApproval is { } __value1 && autoApproval != null)
            {
                return autoApproval(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution>? decision = null,

            global::System.Action<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0)
            {
                decision?.Invoke(__value0);
            }
            else if (AutoApproval is { } __value1)
            {
                autoApproval?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution>? decision = null,
            global::System.Action<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution>? autoApproval = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Decision is { } __value0)
            {
                decision?.Invoke(__value0);
            }
            else if (AutoApproval is { } __value1)
            {
                autoApproval?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Decision,
                typeof(global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution),
                AutoApproval,
                typeof(global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution),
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
        public bool Equals(BetaSpendLimitIncreaseRequestResolution other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSpendLimitIncreaseRequestDecisionResolution?>.Default.Equals(Decision, other.Decision) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaSpendLimitIncreaseRequestAutoApprovalResolution?>.Default.Equals(AutoApproval, other.AutoApproval)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaSpendLimitIncreaseRequestResolution obj1, BetaSpendLimitIncreaseRequestResolution obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaSpendLimitIncreaseRequestResolution>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaSpendLimitIncreaseRequestResolution obj1, BetaSpendLimitIncreaseRequestResolution obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaSpendLimitIncreaseRequestResolution o && Equals(o);
        }
    }
}
