#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Which of the organization's workspaces a telemetry destination covers.<br/>
    /// Several destinations can cover the same workspace. Each of them receives the workspace's spans while it is enabled.<br/>
    /// The workspace list of an `include` or `exclude` destination isn't part of the destination object. List the destination's workspaces to read it. Add or remove one workspace at a time, or replace the whole list with an update. A list holds at most 1,000 workspaces.
    /// </summary>
    public readonly partial struct TelemetryDestinationWorkspaces : global::System.IEquatable<TelemetryDestinationWorkspaces>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesDiscriminatorType? Type { get; }

        /// <summary>
        /// The destination covers every workspace of the organization, including the default workspace, archived workspaces, and workspaces created later. It doesn't have a list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesAll? All { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesAll? All { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(All))]
#endif
        public bool IsAll => All != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAll(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationWorkspacesAll? value)
        {
            value = All;
            return IsAll;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesAll PickAll() => All is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'All' but the value was {ToString()}.");

        /// <summary>
        /// The destination covers the workspaces on its list, and no others.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesInclude? Include { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesInclude? Include { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Include))]
#endif
        public bool IsInclude => Include != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickInclude(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationWorkspacesInclude? value)
        {
            value = Include;
            return IsInclude;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesInclude PickInclude() => Include is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Include' but the value was {ToString()}.");

        /// <summary>
        /// The destination covers every workspace of the organization except the workspaces on its list. A workspace created later is covered until it is added to the list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesExclude? Exclude { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesExclude? Exclude { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Exclude))]
#endif
        public bool IsExclude => Exclude != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickExclude(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.TelemetryDestinationWorkspacesExclude? value)
        {
            value = Exclude;
            return IsExclude;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesExclude PickExclude() => Exclude is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Exclude' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesAll value) => new TelemetryDestinationWorkspaces((global::Anthropic.TelemetryDestinationWorkspacesAll?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesAll?(TelemetryDestinationWorkspaces @this) => @this.All;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesAll? value)
        {
            All = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspaces FromAll(global::Anthropic.TelemetryDestinationWorkspacesAll? value) => new TelemetryDestinationWorkspaces(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesInclude value) => new TelemetryDestinationWorkspaces((global::Anthropic.TelemetryDestinationWorkspacesInclude?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesInclude?(TelemetryDestinationWorkspaces @this) => @this.Include;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesInclude? value)
        {
            Include = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspaces FromInclude(global::Anthropic.TelemetryDestinationWorkspacesInclude? value) => new TelemetryDestinationWorkspaces(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesExclude value) => new TelemetryDestinationWorkspaces((global::Anthropic.TelemetryDestinationWorkspacesExclude?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesExclude?(TelemetryDestinationWorkspaces @this) => @this.Exclude;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspaces(global::Anthropic.TelemetryDestinationWorkspacesExclude? value)
        {
            Exclude = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspaces FromExclude(global::Anthropic.TelemetryDestinationWorkspacesExclude? value) => new TelemetryDestinationWorkspaces(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspaces(
            global::Anthropic.TelemetryDestinationWorkspacesDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationWorkspacesAll? all,
            global::Anthropic.TelemetryDestinationWorkspacesInclude? include,
            global::Anthropic.TelemetryDestinationWorkspacesExclude? exclude
            )
        {
            Type = type;

            All = all;
            Include = include;
            Exclude = exclude;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Exclude as object ??
            Include as object ??
            All as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            All?.ToString() ??
            Include?.ToString() ??
            Exclude?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsAll && !IsInclude && !IsExclude || !IsAll && IsInclude && !IsExclude || !IsAll && !IsInclude && IsExclude;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesAll, TResult>? all = null,
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesInclude, TResult>? include = null,
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesExclude, TResult>? exclude = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (All is { } __value0 && all != null)
            {
                return all(__value0);
            }
            else if (Include is { } __value1 && include != null)
            {
                return include(__value1);
            }
            else if (Exclude is { } __value2 && exclude != null)
            {
                return exclude(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesAll>? all = null,

            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesInclude>? include = null,

            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesExclude>? exclude = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (All is { } __value0)
            {
                all?.Invoke(__value0);
            }
            else if (Include is { } __value1)
            {
                include?.Invoke(__value1);
            }
            else if (Exclude is { } __value2)
            {
                exclude?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesAll>? all = null,
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesInclude>? include = null,
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesExclude>? exclude = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (All is { } __value0)
            {
                all?.Invoke(__value0);
            }
            else if (Include is { } __value1)
            {
                include?.Invoke(__value1);
            }
            else if (Exclude is { } __value2)
            {
                exclude?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                All,
                typeof(global::Anthropic.TelemetryDestinationWorkspacesAll),
                Include,
                typeof(global::Anthropic.TelemetryDestinationWorkspacesInclude),
                Exclude,
                typeof(global::Anthropic.TelemetryDestinationWorkspacesExclude),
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
        public bool Equals(TelemetryDestinationWorkspaces other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesAll?>.Default.Equals(All, other.All) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesInclude?>.Default.Equals(Include, other.Include) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesExclude?>.Default.Equals(Exclude, other.Exclude)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationWorkspaces obj1, TelemetryDestinationWorkspaces obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationWorkspaces>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationWorkspaces obj1, TelemetryDestinationWorkspaces obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationWorkspaces o && Equals(o);
        }
    }
}
