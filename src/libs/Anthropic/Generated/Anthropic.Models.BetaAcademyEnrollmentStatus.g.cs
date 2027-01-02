#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct BetaAcademyEnrollmentStatus : global::System.IEquatable<BetaAcademyEnrollmentStatus>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType? Type { get; }

        /// <summary>
        /// The member has enrolled.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? Enrolled { get; init; }
#else
        public global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? Enrolled { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Enrolled))]
#endif
        public bool IsEnrolled => Enrolled != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickEnrolled(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? value)
        {
            value = Enrolled;
            return IsEnrolled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentEnrolledStatus PickEnrolled() => Enrolled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enrolled' but the value was {ToString()}.");

        /// <summary>
        /// The member has started a lesson.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaAcademyEnrollmentInProgressStatus? InProgress { get; init; }
#else
        public global::Anthropic.BetaAcademyEnrollmentInProgressStatus? InProgress { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(InProgress))]
#endif
        public bool IsInProgress => InProgress != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInProgress(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaAcademyEnrollmentInProgressStatus? value)
        {
            value = InProgress;
            return IsInProgress;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentInProgressStatus PickInProgress() => InProgress is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InProgress' but the value was {ToString()}.");

        /// <summary>
        /// The member has completed the course.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaAcademyEnrollmentCompletedStatus? Completed { get; init; }
#else
        public global::Anthropic.BetaAcademyEnrollmentCompletedStatus? Completed { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Completed))]
#endif
        public bool IsCompleted => Completed != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickCompleted(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaAcademyEnrollmentCompletedStatus? value)
        {
            value = Completed;
            return IsCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentCompletedStatus PickCompleted() => Completed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Completed' but the value was {ToString()}.");

        /// <summary>
        /// The member has withdrawn from the course.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? Withdrawn { get; init; }
#else
        public global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? Withdrawn { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Withdrawn))]
#endif
        public bool IsWithdrawn => Withdrawn != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWithdrawn(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? value)
        {
            value = Withdrawn;
            return IsWithdrawn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus PickWithdrawn() => Withdrawn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Withdrawn' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus value) => new BetaAcademyEnrollmentStatus((global::Anthropic.BetaAcademyEnrollmentEnrolledStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaAcademyEnrollmentEnrolledStatus?(BetaAcademyEnrollmentStatus @this) => @this.Enrolled;

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? value)
        {
            Enrolled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaAcademyEnrollmentStatus FromEnrolled(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? value) => new BetaAcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentInProgressStatus value) => new BetaAcademyEnrollmentStatus((global::Anthropic.BetaAcademyEnrollmentInProgressStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaAcademyEnrollmentInProgressStatus?(BetaAcademyEnrollmentStatus @this) => @this.InProgress;

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentInProgressStatus? value)
        {
            InProgress = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaAcademyEnrollmentStatus FromInProgress(global::Anthropic.BetaAcademyEnrollmentInProgressStatus? value) => new BetaAcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentCompletedStatus value) => new BetaAcademyEnrollmentStatus((global::Anthropic.BetaAcademyEnrollmentCompletedStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaAcademyEnrollmentCompletedStatus?(BetaAcademyEnrollmentStatus @this) => @this.Completed;

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentCompletedStatus? value)
        {
            Completed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaAcademyEnrollmentStatus FromCompleted(global::Anthropic.BetaAcademyEnrollmentCompletedStatus? value) => new BetaAcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus value) => new BetaAcademyEnrollmentStatus((global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus?(BetaAcademyEnrollmentStatus @this) => @this.Withdrawn;

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentStatus(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? value)
        {
            Withdrawn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaAcademyEnrollmentStatus FromWithdrawn(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? value) => new BetaAcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public BetaAcademyEnrollmentStatus(
            global::Anthropic.BetaAcademyEnrollmentStatusDiscriminatorType? type,
            global::Anthropic.BetaAcademyEnrollmentEnrolledStatus? enrolled,
            global::Anthropic.BetaAcademyEnrollmentInProgressStatus? inProgress,
            global::Anthropic.BetaAcademyEnrollmentCompletedStatus? completed,
            global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus? withdrawn
            )
        {
            Type = type;

            Enrolled = enrolled;
            InProgress = inProgress;
            Completed = completed;
            Withdrawn = withdrawn;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Withdrawn as object ??
            Completed as object ??
            InProgress as object ??
            Enrolled as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Enrolled?.ToString() ??
            InProgress?.ToString() ??
            Completed?.ToString() ??
            Withdrawn?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsEnrolled && !IsInProgress && !IsCompleted && !IsWithdrawn || !IsEnrolled && IsInProgress && !IsCompleted && !IsWithdrawn || !IsEnrolled && !IsInProgress && IsCompleted && !IsWithdrawn || !IsEnrolled && !IsInProgress && !IsCompleted && IsWithdrawn;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus, TResult>? enrolled = null,
            global::System.Func<global::Anthropic.BetaAcademyEnrollmentInProgressStatus, TResult>? inProgress = null,
            global::System.Func<global::Anthropic.BetaAcademyEnrollmentCompletedStatus, TResult>? completed = null,
            global::System.Func<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus, TResult>? withdrawn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enrolled is { } __value0 && enrolled != null)
            {
                return enrolled(__value0);
            }
            else if (InProgress is { } __value1 && inProgress != null)
            {
                return inProgress(__value1);
            }
            else if (Completed is { } __value2 && completed != null)
            {
                return completed(__value2);
            }
            else if (Withdrawn is { } __value3 && withdrawn != null)
            {
                return withdrawn(__value3);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus>? enrolled = null,

            global::System.Action<global::Anthropic.BetaAcademyEnrollmentInProgressStatus>? inProgress = null,

            global::System.Action<global::Anthropic.BetaAcademyEnrollmentCompletedStatus>? completed = null,

            global::System.Action<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus>? withdrawn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enrolled is { } __value0)
            {
                enrolled?.Invoke(__value0);
            }
            else if (InProgress is { } __value1)
            {
                inProgress?.Invoke(__value1);
            }
            else if (Completed is { } __value2)
            {
                completed?.Invoke(__value2);
            }
            else if (Withdrawn is { } __value3)
            {
                withdrawn?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus>? enrolled = null,
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentInProgressStatus>? inProgress = null,
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentCompletedStatus>? completed = null,
            global::System.Action<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus>? withdrawn = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Enrolled is { } __value0)
            {
                enrolled?.Invoke(__value0);
            }
            else if (InProgress is { } __value1)
            {
                inProgress?.Invoke(__value1);
            }
            else if (Completed is { } __value2)
            {
                completed?.Invoke(__value2);
            }
            else if (Withdrawn is { } __value3)
            {
                withdrawn?.Invoke(__value3);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Enrolled,
                typeof(global::Anthropic.BetaAcademyEnrollmentEnrolledStatus),
                InProgress,
                typeof(global::Anthropic.BetaAcademyEnrollmentInProgressStatus),
                Completed,
                typeof(global::Anthropic.BetaAcademyEnrollmentCompletedStatus),
                Withdrawn,
                typeof(global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus),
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
        public bool Equals(BetaAcademyEnrollmentStatus other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaAcademyEnrollmentEnrolledStatus?>.Default.Equals(Enrolled, other.Enrolled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaAcademyEnrollmentInProgressStatus?>.Default.Equals(InProgress, other.InProgress) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaAcademyEnrollmentCompletedStatus?>.Default.Equals(Completed, other.Completed) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaAcademyEnrollmentWithdrawnStatus?>.Default.Equals(Withdrawn, other.Withdrawn)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaAcademyEnrollmentStatus obj1, BetaAcademyEnrollmentStatus obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaAcademyEnrollmentStatus>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaAcademyEnrollmentStatus obj1, BetaAcademyEnrollmentStatus obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaAcademyEnrollmentStatus o && Equals(o);
        }
    }
}
