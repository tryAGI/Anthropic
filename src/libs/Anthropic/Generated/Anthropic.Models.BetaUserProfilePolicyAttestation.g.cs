#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Anthropic
{
    /// <summary>
    /// A recorded policy attestation and how the platform established it, discriminated by `type`: `list`, `policy` or `unspecified`. Treat a `type` you do not recognize as `unspecified`; more may be added.
    /// </summary>
    public readonly partial struct BetaUserProfilePolicyAttestation : global::System.IEquatable<BetaUserProfilePolicyAttestation>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaUserProfilePolicyAttestationDiscriminatorType? Type { get; }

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
        /// The attestation was recorded without saying how it was established.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? Unspecified { get; init; }
#else
        public global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? Unspecified { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Unspecified))]
#endif
        public bool IsUnspecified => Unspecified != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickUnspecified(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? value)
        {
            value = Unspecified;
            return IsUnspecified;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Anthropic.BetaUserProfilePolicyAttestationUnspecified PickUnspecified() => Unspecified is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Unspecified' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationListMatch value) => new BetaUserProfilePolicyAttestation((global::Anthropic.BetaUserProfilePolicyAttestationListMatch?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaUserProfilePolicyAttestationListMatch?(BetaUserProfilePolicyAttestation @this) => @this.List;

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationListMatch? value)
        {
            List = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaUserProfilePolicyAttestation FromList(global::Anthropic.BetaUserProfilePolicyAttestationListMatch? value) => new BetaUserProfilePolicyAttestation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationDefinition value) => new BetaUserProfilePolicyAttestation((global::Anthropic.BetaUserProfilePolicyAttestationDefinition?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaUserProfilePolicyAttestationDefinition?(BetaUserProfilePolicyAttestation @this) => @this.Policy;

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationDefinition? value)
        {
            Policy = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaUserProfilePolicyAttestation FromPolicy(global::Anthropic.BetaUserProfilePolicyAttestationDefinition? value) => new BetaUserProfilePolicyAttestation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified value) => new BetaUserProfilePolicyAttestation((global::Anthropic.BetaUserProfilePolicyAttestationUnspecified?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Anthropic.BetaUserProfilePolicyAttestationUnspecified?(BetaUserProfilePolicyAttestation @this) => @this.Unspecified;

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestation(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? value)
        {
            Unspecified = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static BetaUserProfilePolicyAttestation FromUnspecified(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? value) => new BetaUserProfilePolicyAttestation(value);

        /// <summary>
        ///
        /// </summary>
        public BetaUserProfilePolicyAttestation(
            global::Anthropic.BetaUserProfilePolicyAttestationDiscriminatorType? type,
            global::Anthropic.BetaUserProfilePolicyAttestationListMatch? list,
            global::Anthropic.BetaUserProfilePolicyAttestationDefinition? policy,
            global::Anthropic.BetaUserProfilePolicyAttestationUnspecified? unspecified
            )
        {
            Type = type;

            List = list;
            Policy = policy;
            Unspecified = unspecified;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Unspecified as object ??
            Policy as object ??
            List as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            List?.ToString() ??
            Policy?.ToString() ??
            Unspecified?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsList && !IsPolicy && !IsUnspecified || !IsList && IsPolicy && !IsUnspecified || !IsList && !IsPolicy && IsUnspecified;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Anthropic.BetaUserProfilePolicyAttestationListMatch, TResult>? list = null,
            global::System.Func<global::Anthropic.BetaUserProfilePolicyAttestationDefinition, TResult>? policy = null,
            global::System.Func<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified, TResult>? unspecified = null,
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
            else if (Unspecified is { } __value2 && unspecified != null)
            {
                return unspecified(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationListMatch>? list = null,

            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationDefinition>? policy = null,

            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified>? unspecified = null,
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
            else if (Unspecified is { } __value2)
            {
                unspecified?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationListMatch>? list = null,
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationDefinition>? policy = null,
            global::System.Action<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified>? unspecified = null,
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
            else if (Unspecified is { } __value2)
            {
                unspecified?.Invoke(__value2);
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
                Unspecified,
                typeof(global::Anthropic.BetaUserProfilePolicyAttestationUnspecified),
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
        public bool Equals(BetaUserProfilePolicyAttestation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaUserProfilePolicyAttestationListMatch?>.Default.Equals(List, other.List) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaUserProfilePolicyAttestationDefinition?>.Default.Equals(Policy, other.Policy) &&
                global::System.Collections.Generic.EqualityComparer<global::Anthropic.BetaUserProfilePolicyAttestationUnspecified?>.Default.Equals(Unspecified, other.Unspecified)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(BetaUserProfilePolicyAttestation obj1, BetaUserProfilePolicyAttestation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<BetaUserProfilePolicyAttestation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(BetaUserProfilePolicyAttestation obj1, BetaUserProfilePolicyAttestation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is BetaUserProfilePolicyAttestation o && Equals(o);
        }
    }
}
