#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaManagedAgentsSessionThreadStatusIdleEventStopReason : global::System.IEquatable<BetaManagedAgentsSessionThreadStatusIdleEventStopReason>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEventStopReasonDiscriminatorType? Type { get; }

        /// <summary>
        /// The agent completed its turn naturally and is ready for the next user message.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionEndTurn? EndTurn { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionEndTurn? EndTurn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(EndTurn))]
#endif
        public bool IsEndTurn => EndTurn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEndTurn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionEndTurn? value)
        {
            value = EndTurn;
            return IsEndTurn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionEndTurn PickEndTurn() => EndTurn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'EndTurn' but the value was {ToString()}.");

        /// <summary>
        /// The agent is idle waiting on one or more blocking user-input events (tool confirmation, custom tool result, etc.). Resolving all of them transitions the session back to running. If the session has `async_tools` enabled, it can also go back to running after some of them are resolved, after an accepted `user.message`, or with no input from the client.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionRequiresAction? RequiresAction { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionRequiresAction? RequiresAction { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RequiresAction))]
#endif
        public bool IsRequiresAction => RequiresAction != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRequiresAction(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionRequiresAction? value)
        {
            value = RequiresAction;
            return IsRequiresAction;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionRequiresAction PickRequiresAction() => RequiresAction is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RequiresAction' but the value was {ToString()}.");

        /// <summary>
        /// The turn ended because repeated errors exhausted the retry budget or an error escalated to `retry_status: 'exhausted'`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? RetriesExhausted { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? RetriesExhausted { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(RetriesExhausted))]
#endif
        public bool IsRetriesExhausted => RetriesExhausted != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRetriesExhausted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? value)
        {
            value = RetriesExhausted;
            return IsRetriesExhausted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionRetriesExhausted PickRetriesExhausted() => RetriesExhausted is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'RetriesExhausted' but the value was {ToString()}.");

        /// <summary>
        /// The agent stopped because the session's tracked list cost reached its budget, or because its usage includes a model with no list price (which the budget cannot measure). Raise the budget to continue — or, if raising is rejected because a model has no list price, remove the budget.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionBudgetReached? BudgetReached { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionBudgetReached? BudgetReached { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(BudgetReached))]
#endif
        public bool IsBudgetReached => BudgetReached != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickBudgetReached(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionBudgetReached? value)
        {
            value = BudgetReached;
            return IsBudgetReached;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionBudgetReached PickBudgetReached() => BudgetReached is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'BudgetReached' but the value was {ToString()}.");

        /// <summary>
        /// The turn ended because the model's response was refused, for example by a safety classifier.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaManagedAgentsSessionRefusal? Refusal { get; init; }
#else
        public global::Anthropic.BetaManagedAgentsSessionRefusal? Refusal { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Refusal))]
#endif
        public bool IsRefusal => Refusal != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickRefusal(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaManagedAgentsSessionRefusal? value)
        {
            value = Refusal;
            return IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaManagedAgentsSessionRefusal PickRefusal() => Refusal is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Refusal' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionEndTurn value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason((global::Anthropic.BetaManagedAgentsSessionEndTurn?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionEndTurn?(BetaManagedAgentsSessionThreadStatusIdleEventStopReason @this) => @this.EndTurn;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionEndTurn? value)
        {
            EndTurn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionThreadStatusIdleEventStopReason FromEndTurn(global::Anthropic.BetaManagedAgentsSessionEndTurn? value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRequiresAction value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason((global::Anthropic.BetaManagedAgentsSessionRequiresAction?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionRequiresAction?(BetaManagedAgentsSessionThreadStatusIdleEventStopReason @this) => @this.RequiresAction;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRequiresAction? value)
        {
            RequiresAction = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionThreadStatusIdleEventStopReason FromRequiresAction(global::Anthropic.BetaManagedAgentsSessionRequiresAction? value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRetriesExhausted value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason((global::Anthropic.BetaManagedAgentsSessionRetriesExhausted?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionRetriesExhausted?(BetaManagedAgentsSessionThreadStatusIdleEventStopReason @this) => @this.RetriesExhausted;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? value)
        {
            RetriesExhausted = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionThreadStatusIdleEventStopReason FromRetriesExhausted(global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionBudgetReached value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason((global::Anthropic.BetaManagedAgentsSessionBudgetReached?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionBudgetReached?(BetaManagedAgentsSessionThreadStatusIdleEventStopReason @this) => @this.BudgetReached;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionBudgetReached? value)
        {
            BudgetReached = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionThreadStatusIdleEventStopReason FromBudgetReached(global::Anthropic.BetaManagedAgentsSessionBudgetReached? value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRefusal value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason((global::Anthropic.BetaManagedAgentsSessionRefusal?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaManagedAgentsSessionRefusal?(BetaManagedAgentsSessionThreadStatusIdleEventStopReason @this) => @this.Refusal;

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(global::Anthropic.BetaManagedAgentsSessionRefusal? value)
        {
            Refusal = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaManagedAgentsSessionThreadStatusIdleEventStopReason FromRefusal(global::Anthropic.BetaManagedAgentsSessionRefusal? value) => new BetaManagedAgentsSessionThreadStatusIdleEventStopReason(value);

        /// <summary>
        ///
        /// </summary>
        public BetaManagedAgentsSessionThreadStatusIdleEventStopReason(
            global::Anthropic.BetaManagedAgentsSessionThreadStatusIdleEventStopReasonDiscriminatorType? type,
            global::Anthropic.BetaManagedAgentsSessionEndTurn? endTurn,
            global::Anthropic.BetaManagedAgentsSessionRequiresAction? requiresAction,
            global::Anthropic.BetaManagedAgentsSessionRetriesExhausted? retriesExhausted,
            global::Anthropic.BetaManagedAgentsSessionBudgetReached? budgetReached,
            global::Anthropic.BetaManagedAgentsSessionRefusal? refusal
            )
        {
            Type = type;

            EndTurn = endTurn;
            RequiresAction = requiresAction;
            RetriesExhausted = retriesExhausted;
            BudgetReached = budgetReached;
            Refusal = refusal;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Refusal as object ??
            BudgetReached as object ??
            RetriesExhausted as object ??
            RequiresAction as object ??
            EndTurn as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            EndTurn?.ToString() ??
            RequiresAction?.ToString() ??
            RetriesExhausted?.ToString() ??
            BudgetReached?.ToString() ??
            Refusal?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEndTurn && !IsRequiresAction && !IsRetriesExhausted && !IsBudgetReached && !IsRefusal || !IsEndTurn && IsRequiresAction && !IsRetriesExhausted && !IsBudgetReached && !IsRefusal || !IsEndTurn && !IsRequiresAction && IsRetriesExhausted && !IsBudgetReached && !IsRefusal || !IsEndTurn && !IsRequiresAction && !IsRetriesExhausted && IsBudgetReached && !IsRefusal || !IsEndTurn && !IsRequiresAction && !IsRetriesExhausted && !IsBudgetReached && IsRefusal;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionEndTurn, TResult>? endTurn = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionRequiresAction, TResult>? requiresAction = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionRetriesExhausted, TResult>? retriesExhausted = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionBudgetReached, TResult>? budgetReached = null,
            global::System.Func<global::Anthropic.BetaManagedAgentsSessionRefusal, TResult>? refusal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndTurn is { } __value0 && endTurn != null)
            {
                return endTurn(__value0);
            }
            else if (RequiresAction is { } __value1 && requiresAction != null)
            {
                return requiresAction(__value1);
            }
            else if (RetriesExhausted is { } __value2 && retriesExhausted != null)
            {
                return retriesExhausted(__value2);
            }
            else if (BudgetReached is { } __value3 && budgetReached != null)
            {
                return budgetReached(__value3);
            }
            else if (Refusal is { } __value4 && refusal != null)
            {
                return refusal(__value4);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionEndTurn>? endTurn = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRequiresAction>? requiresAction = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRetriesExhausted>? retriesExhausted = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionBudgetReached>? budgetReached = null,

            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRefusal>? refusal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndTurn is { } __value0)
            {
                endTurn?.Invoke(__value0);
            }
            else if (RequiresAction is { } __value1)
            {
                requiresAction?.Invoke(__value1);
            }
            else if (RetriesExhausted is { } __value2)
            {
                retriesExhausted?.Invoke(__value2);
            }
            else if (BudgetReached is { } __value3)
            {
                budgetReached?.Invoke(__value3);
            }
            else if (Refusal is { } __value4)
            {
                refusal?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionEndTurn>? endTurn = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRequiresAction>? requiresAction = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRetriesExhausted>? retriesExhausted = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionBudgetReached>? budgetReached = null,
            global::System.Action<global::Anthropic.BetaManagedAgentsSessionRefusal>? refusal = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (EndTurn is { } __value0)
            {
                endTurn?.Invoke(__value0);
            }
            else if (RequiresAction is { } __value1)
            {
                requiresAction?.Invoke(__value1);
            }
            else if (RetriesExhausted is { } __value2)
            {
                retriesExhausted?.Invoke(__value2);
            }
            else if (BudgetReached is { } __value3)
            {
                budgetReached?.Invoke(__value3);
            }
            else if (Refusal is { } __value4)
            {
                refusal?.Invoke(__value4);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                EndTurn,
                typeof(global::Anthropic.BetaManagedAgentsSessionEndTurn),
                RequiresAction,
                typeof(global::Anthropic.BetaManagedAgentsSessionRequiresAction),
                RetriesExhausted,
                typeof(global::Anthropic.BetaManagedAgentsSessionRetriesExhausted),
                BudgetReached,
                typeof(global::Anthropic.BetaManagedAgentsSessionBudgetReached),
                Refusal,
                typeof(global::Anthropic.BetaManagedAgentsSessionRefusal),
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
        public bool Equals(BetaManagedAgentsSessionThreadStatusIdleEventStopReason other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionEndTurn?>.Default.Equals(EndTurn, other.EndTurn) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionRequiresAction?>.Default.Equals(RequiresAction, other.RequiresAction) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionRetriesExhausted?>.Default.Equals(RetriesExhausted, other.RetriesExhausted) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionBudgetReached?>.Default.Equals(BudgetReached, other.BudgetReached) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaManagedAgentsSessionRefusal?>.Default.Equals(Refusal, other.Refusal)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaManagedAgentsSessionThreadStatusIdleEventStopReason obj1, BetaManagedAgentsSessionThreadStatusIdleEventStopReason obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaManagedAgentsSessionThreadStatusIdleEventStopReason>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaManagedAgentsSessionThreadStatusIdleEventStopReason obj1, BetaManagedAgentsSessionThreadStatusIdleEventStopReason obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaManagedAgentsSessionThreadStatusIdleEventStopReason o && Equals(o);
        }
    }
}
