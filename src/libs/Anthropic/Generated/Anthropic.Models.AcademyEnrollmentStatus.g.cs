#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AcademyEnrollmentStatus : global::System.IEquatable<AcademyEnrollmentStatus>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.AcademyEnrollmentStatusDiscriminatorType? Type { get; }

        /// <summary>
        /// The member has enrolled.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.AcademyEnrollmentEnrolledStatus? Enrolled { get; init; }
#else
        public global::Anthropic.AcademyEnrollmentEnrolledStatus? Enrolled { get; }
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
            out global::Anthropic.AcademyEnrollmentEnrolledStatus? value)
        {
            value = Enrolled;
            return IsEnrolled;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.AcademyEnrollmentEnrolledStatus PickEnrolled() => Enrolled is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Enrolled' but the value was {ToString()}.");

        /// <summary>
        /// The member has started a lesson.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.AcademyEnrollmentInProgressStatus? InProgress { get; init; }
#else
        public global::Anthropic.AcademyEnrollmentInProgressStatus? InProgress { get; }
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
            out global::Anthropic.AcademyEnrollmentInProgressStatus? value)
        {
            value = InProgress;
            return IsInProgress;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.AcademyEnrollmentInProgressStatus PickInProgress() => InProgress is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'InProgress' but the value was {ToString()}.");

        /// <summary>
        /// The member has completed the course.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.AcademyEnrollmentCompletedStatus? Completed { get; init; }
#else
        public global::Anthropic.AcademyEnrollmentCompletedStatus? Completed { get; }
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
            out global::Anthropic.AcademyEnrollmentCompletedStatus? value)
        {
            value = Completed;
            return IsCompleted;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.AcademyEnrollmentCompletedStatus PickCompleted() => Completed is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Completed' but the value was {ToString()}.");

        /// <summary>
        /// The member has withdrawn from the course.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.AcademyEnrollmentWithdrawnStatus? Withdrawn { get; init; }
#else
        public global::Anthropic.AcademyEnrollmentWithdrawnStatus? Withdrawn { get; }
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
            out global::Anthropic.AcademyEnrollmentWithdrawnStatus? value)
        {
            value = Withdrawn;
            return IsWithdrawn;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.AcademyEnrollmentWithdrawnStatus PickWithdrawn() => Withdrawn is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Withdrawn' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentEnrolledStatus value) => new AcademyEnrollmentStatus((global::Anthropic.AcademyEnrollmentEnrolledStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.AcademyEnrollmentEnrolledStatus?(AcademyEnrollmentStatus @this) => @this.Enrolled;

        /// <summary>
        ///
        /// </summary>
        public AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentEnrolledStatus? value)
        {
            Enrolled = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AcademyEnrollmentStatus FromEnrolled(global::Anthropic.AcademyEnrollmentEnrolledStatus? value) => new AcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentInProgressStatus value) => new AcademyEnrollmentStatus((global::Anthropic.AcademyEnrollmentInProgressStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.AcademyEnrollmentInProgressStatus?(AcademyEnrollmentStatus @this) => @this.InProgress;

        /// <summary>
        ///
        /// </summary>
        public AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentInProgressStatus? value)
        {
            InProgress = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AcademyEnrollmentStatus FromInProgress(global::Anthropic.AcademyEnrollmentInProgressStatus? value) => new AcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentCompletedStatus value) => new AcademyEnrollmentStatus((global::Anthropic.AcademyEnrollmentCompletedStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.AcademyEnrollmentCompletedStatus?(AcademyEnrollmentStatus @this) => @this.Completed;

        /// <summary>
        ///
        /// </summary>
        public AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentCompletedStatus? value)
        {
            Completed = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AcademyEnrollmentStatus FromCompleted(global::Anthropic.AcademyEnrollmentCompletedStatus? value) => new AcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentWithdrawnStatus value) => new AcademyEnrollmentStatus((global::Anthropic.AcademyEnrollmentWithdrawnStatus?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.AcademyEnrollmentWithdrawnStatus?(AcademyEnrollmentStatus @this) => @this.Withdrawn;

        /// <summary>
        ///
        /// </summary>
        public AcademyEnrollmentStatus(global::Anthropic.AcademyEnrollmentWithdrawnStatus? value)
        {
            Withdrawn = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AcademyEnrollmentStatus FromWithdrawn(global::Anthropic.AcademyEnrollmentWithdrawnStatus? value) => new AcademyEnrollmentStatus(value);

        /// <summary>
        ///
        /// </summary>
        public AcademyEnrollmentStatus(
            global::Anthropic.AcademyEnrollmentStatusDiscriminatorType? type,
            global::Anthropic.AcademyEnrollmentEnrolledStatus? enrolled,
            global::Anthropic.AcademyEnrollmentInProgressStatus? inProgress,
            global::Anthropic.AcademyEnrollmentCompletedStatus? completed,
            global::Anthropic.AcademyEnrollmentWithdrawnStatus? withdrawn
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
            global::System.Func<global::Anthropic.AcademyEnrollmentEnrolledStatus, TResult>? enrolled = null,
            global::System.Func<global::Anthropic.AcademyEnrollmentInProgressStatus, TResult>? inProgress = null,
            global::System.Func<global::Anthropic.AcademyEnrollmentCompletedStatus, TResult>? completed = null,
            global::System.Func<global::Anthropic.AcademyEnrollmentWithdrawnStatus, TResult>? withdrawn = null,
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
            global::System.Action<global::Anthropic.AcademyEnrollmentEnrolledStatus>? enrolled = null,

            global::System.Action<global::Anthropic.AcademyEnrollmentInProgressStatus>? inProgress = null,

            global::System.Action<global::Anthropic.AcademyEnrollmentCompletedStatus>? completed = null,

            global::System.Action<global::Anthropic.AcademyEnrollmentWithdrawnStatus>? withdrawn = null,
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
            global::System.Action<global::Anthropic.AcademyEnrollmentEnrolledStatus>? enrolled = null,
            global::System.Action<global::Anthropic.AcademyEnrollmentInProgressStatus>? inProgress = null,
            global::System.Action<global::Anthropic.AcademyEnrollmentCompletedStatus>? completed = null,
            global::System.Action<global::Anthropic.AcademyEnrollmentWithdrawnStatus>? withdrawn = null,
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
                typeof(global::Anthropic.AcademyEnrollmentEnrolledStatus),
                InProgress,
                typeof(global::Anthropic.AcademyEnrollmentInProgressStatus),
                Completed,
                typeof(global::Anthropic.AcademyEnrollmentCompletedStatus),
                Withdrawn,
                typeof(global::Anthropic.AcademyEnrollmentWithdrawnStatus),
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
        public bool Equals(AcademyEnrollmentStatus other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.AcademyEnrollmentEnrolledStatus?>.Default.Equals(Enrolled, other.Enrolled) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.AcademyEnrollmentInProgressStatus?>.Default.Equals(InProgress, other.InProgress) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.AcademyEnrollmentCompletedStatus?>.Default.Equals(Completed, other.Completed) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.AcademyEnrollmentWithdrawnStatus?>.Default.Equals(Withdrawn, other.Withdrawn)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AcademyEnrollmentStatus obj1, AcademyEnrollmentStatus obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AcademyEnrollmentStatus>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AcademyEnrollmentStatus obj1, AcademyEnrollmentStatus obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AcademyEnrollmentStatus o && Equals(o);
        }
    }
}
