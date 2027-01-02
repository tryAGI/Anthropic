#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// Which of the organization's workspaces a telemetry destination covers, as a create or update request sets it.
    /// </summary>
    public readonly partial struct TelemetryDestinationWorkspacesParams : global::System.IEquatable<TelemetryDestinationWorkspacesParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// Cover every workspace of the organization. Doesn't take `workspace_ids`.<br/>
        /// An update that sets `all` empties the destination's workspace list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesAllParams? All { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesAllParams? All { get; }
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
            out global::Anthropic.TelemetryDestinationWorkspacesAllParams? value)
        {
            value = All;
            return IsAll;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesAllParams PickAll() => All is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'All' but the value was {ToString()}.");

        /// <summary>
        /// Cover only the workspaces on the list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? Include { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? Include { get; }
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
            out global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? value)
        {
            value = Include;
            return IsInclude;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesIncludeParams PickInclude() => Include is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Include' but the value was {ToString()}.");

        /// <summary>
        /// Cover every workspace of the organization except the workspaces on the list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? Exclude { get; init; }
#else
        public global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? Exclude { get; }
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
            out global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? value)
        {
            value = Exclude;
            return IsExclude;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.TelemetryDestinationWorkspacesExcludeParams PickExclude() => Exclude is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Exclude' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesAllParams value) => new TelemetryDestinationWorkspacesParams((global::Anthropic.TelemetryDestinationWorkspacesAllParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesAllParams?(TelemetryDestinationWorkspacesParams @this) => @this.All;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesAllParams? value)
        {
            All = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspacesParams FromAll(global::Anthropic.TelemetryDestinationWorkspacesAllParams? value) => new TelemetryDestinationWorkspacesParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams value) => new TelemetryDestinationWorkspacesParams((global::Anthropic.TelemetryDestinationWorkspacesIncludeParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesIncludeParams?(TelemetryDestinationWorkspacesParams @this) => @this.Include;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? value)
        {
            Include = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspacesParams FromInclude(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? value) => new TelemetryDestinationWorkspacesParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams value) => new TelemetryDestinationWorkspacesParams((global::Anthropic.TelemetryDestinationWorkspacesExcludeParams?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.TelemetryDestinationWorkspacesExcludeParams?(TelemetryDestinationWorkspacesParams @this) => @this.Exclude;

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspacesParams(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? value)
        {
            Exclude = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static TelemetryDestinationWorkspacesParams FromExclude(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? value) => new TelemetryDestinationWorkspacesParams(value);

        /// <summary>
        ///
        /// </summary>
        public TelemetryDestinationWorkspacesParams(
            global::Anthropic.TelemetryDestinationWorkspacesParamsDiscriminatorType? type,
            global::Anthropic.TelemetryDestinationWorkspacesAllParams? all,
            global::Anthropic.TelemetryDestinationWorkspacesIncludeParams? include,
            global::Anthropic.TelemetryDestinationWorkspacesExcludeParams? exclude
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
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesAllParams, TResult>? all = null,
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams, TResult>? include = null,
            global::System.Func<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams, TResult>? exclude = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesAllParams>? all = null,

            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams>? include = null,

            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams>? exclude = null,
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
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesAllParams>? all = null,
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams>? include = null,
            global::System.Action<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams>? exclude = null,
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
                typeof(global::Anthropic.TelemetryDestinationWorkspacesAllParams),
                Include,
                typeof(global::Anthropic.TelemetryDestinationWorkspacesIncludeParams),
                Exclude,
                typeof(global::Anthropic.TelemetryDestinationWorkspacesExcludeParams),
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
        public bool Equals(TelemetryDestinationWorkspacesParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesAllParams?>.Default.Equals(All, other.All) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesIncludeParams?>.Default.Equals(Include, other.Include) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.TelemetryDestinationWorkspacesExcludeParams?>.Default.Equals(Exclude, other.Exclude)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(TelemetryDestinationWorkspacesParams obj1, TelemetryDestinationWorkspacesParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<TelemetryDestinationWorkspacesParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(TelemetryDestinationWorkspacesParams obj1, TelemetryDestinationWorkspacesParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is TelemetryDestinationWorkspacesParams o && Equals(o);
        }
    }
}
