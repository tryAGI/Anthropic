#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A policy attestation to record and how the platform established it, discriminated by `type`: `list` or `policy`.
    /// </summary>
    public readonly partial struct BetaUserProfilePolicyAttestationParams : global::System.IEquatable<BetaUserProfilePolicyAttestationParams>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminatorType? Type { get; }

        /// <summary>
        /// The platform found the end customer in a version of the attestation key's eligibility list.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaUserProfilePolicyAttestationListMatch? List { get; init; }
#else
        public global::Anthropic.BetaUserProfilePolicyAttestationListMatch? List { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(List))]
#endif
        public bool IsList => List != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickList(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaUserProfilePolicyAttestationListMatch? value)
        {
            value = List;
            return IsList;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaUserProfilePolicyAttestationListMatch PickList() => List is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'List' but the value was {ToString()}.");

        /// <summary>
        /// The platform itself applied the definition in the attestation key's policy. Only platforms that Anthropic has approved to apply the definition themselves may use this type. Others use `list`.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaUserProfilePolicyAttestationDefinition? Policy { get; init; }
#else
        public global::Anthropic.BetaUserProfilePolicyAttestationDefinition? Policy { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Policy))]
#endif
        public bool IsPolicy => Policy != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPolicy(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaUserProfilePolicyAttestationDefinition? value)
        {
            value = Policy;
            return IsPolicy;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaUserProfilePolicyAttestationDefinition PickPolicy() => Policy is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Policy' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaUserProfilePolicyAttestationParams(global::Anthropic.BetaUserProfilePolicyAttestationListMatch value) => new BetaUserProfilePolicyAttestationParams((global::Anthropic.BetaUserProfilePolicyAttestationListMatch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaUserProfilePolicyAttestationListMatch?(BetaUserProfilePolicyAttestationParams @this) => @this.List;

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestationParams(global::Anthropic.BetaUserProfilePolicyAttestationListMatch? value)
        {
            List = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaUserProfilePolicyAttestationParams FromList(global::Anthropic.BetaUserProfilePolicyAttestationListMatch? value) => new BetaUserProfilePolicyAttestationParams(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaUserProfilePolicyAttestationParams(global::Anthropic.BetaUserProfilePolicyAttestationDefinition value) => new BetaUserProfilePolicyAttestationParams((global::Anthropic.BetaUserProfilePolicyAttestationDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaUserProfilePolicyAttestationDefinition?(BetaUserProfilePolicyAttestationParams @this) => @this.Policy;

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestationParams(global::Anthropic.BetaUserProfilePolicyAttestationDefinition? value)
        {
            Policy = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaUserProfilePolicyAttestationParams FromPolicy(global::Anthropic.BetaUserProfilePolicyAttestationDefinition? value) => new BetaUserProfilePolicyAttestationParams(value);

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestationParams(
            global::Anthropic.BetaUserProfilePolicyAttestationParamsDiscriminatorType? type,
            global::Anthropic.BetaUserProfilePolicyAttestationListMatch? list,
            global::Anthropic.BetaUserProfilePolicyAttestationDefinition? policy
            )
        {
            Type = type;

            List = list;
            Policy = policy;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Policy as object ??
            List as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            List?.ToString() ??
            Policy?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsList && !IsPolicy || !IsList && IsPolicy;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaUserProfilePolicyAttestationListMatch, TResult>? list = null,
            global::System.Func<global::Anthropic.BetaUserProfilePolicyAttestationDefinition, TResult>? policy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (List is { } __value0 && list != null)
            {
                return list(__value0);
            }
            else if (Policy is { } __value1 && policy != null)
            {
                return policy(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationListMatch>? list = null,

            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationDefinition>? policy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (List is { } __value0)
            {
                list?.Invoke(__value0);
            }
            else if (Policy is { } __value1)
            {
                policy?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationListMatch>? list = null,
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationDefinition>? policy = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (List is { } __value0)
            {
                list?.Invoke(__value0);
            }
            else if (Policy is { } __value1)
            {
                policy?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                List,
                typeof(global::Anthropic.BetaUserProfilePolicyAttestationListMatch),
                Policy,
                typeof(global::Anthropic.BetaUserProfilePolicyAttestationDefinition),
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
        public bool Equals(BetaUserProfilePolicyAttestationParams other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaUserProfilePolicyAttestationListMatch?>.Default.Equals(List, other.List) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaUserProfilePolicyAttestationDefinition?>.Default.Equals(Policy, other.Policy)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaUserProfilePolicyAttestationParams obj1, BetaUserProfilePolicyAttestationParams obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaUserProfilePolicyAttestationParams>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaUserProfilePolicyAttestationParams obj1, BetaUserProfilePolicyAttestationParams obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaUserProfilePolicyAttestationParams o && Equals(o);
        }
    }
}
