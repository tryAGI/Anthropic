
#nullable enable

namespace Anthropic
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> : global::System.IEquatable<AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>>
    {
        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T1? Value1 { get; init; }
#else
        public T1? Value1 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value1))]
#endif
        public bool IsValue1 => Value1 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue1(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T1? value)
        {
            value = Value1;
            return IsValue1;
        }

        /// <summary>
        ///
        /// </summary>
        public T1 PickValue1() => Value1 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value1' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T2? Value2 { get; init; }
#else
        public T2? Value2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value2))]
#endif
        public bool IsValue2 => Value2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T2? value)
        {
            value = Value2;
            return IsValue2;
        }

        /// <summary>
        ///
        /// </summary>
        public T2 PickValue2() => Value2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value2' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T3? Value3 { get; init; }
#else
        public T3? Value3 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value3))]
#endif
        public bool IsValue3 => Value3 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue3(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T3? value)
        {
            value = Value3;
            return IsValue3;
        }

        /// <summary>
        ///
        /// </summary>
        public T3 PickValue3() => Value3 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value3' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T4? Value4 { get; init; }
#else
        public T4? Value4 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value4))]
#endif
        public bool IsValue4 => Value4 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue4(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T4? value)
        {
            value = Value4;
            return IsValue4;
        }

        /// <summary>
        ///
        /// </summary>
        public T4 PickValue4() => Value4 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value4' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T5? Value5 { get; init; }
#else
        public T5? Value5 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value5))]
#endif
        public bool IsValue5 => Value5 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue5(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T5? value)
        {
            value = Value5;
            return IsValue5;
        }

        /// <summary>
        ///
        /// </summary>
        public T5 PickValue5() => Value5 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value5' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T6? Value6 { get; init; }
#else
        public T6? Value6 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value6))]
#endif
        public bool IsValue6 => Value6 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue6(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T6? value)
        {
            value = Value6;
            return IsValue6;
        }

        /// <summary>
        ///
        /// </summary>
        public T6 PickValue6() => Value6 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value6' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T7? Value7 { get; init; }
#else
        public T7? Value7 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value7))]
#endif
        public bool IsValue7 => Value7 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue7(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T7? value)
        {
            value = Value7;
            return IsValue7;
        }

        /// <summary>
        ///
        /// </summary>
        public T7 PickValue7() => Value7 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value7' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T8? Value8 { get; init; }
#else
        public T8? Value8 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value8))]
#endif
        public bool IsValue8 => Value8 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue8(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T8? value)
        {
            value = Value8;
            return IsValue8;
        }

        /// <summary>
        ///
        /// </summary>
        public T8 PickValue8() => Value8 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value8' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T9? Value9 { get; init; }
#else
        public T9? Value9 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value9))]
#endif
        public bool IsValue9 => Value9 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue9(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T9? value)
        {
            value = Value9;
            return IsValue9;
        }

        /// <summary>
        ///
        /// </summary>
        public T9 PickValue9() => Value9 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value9' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T10? Value10 { get; init; }
#else
        public T10? Value10 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value10))]
#endif
        public bool IsValue10 => Value10 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue10(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T10? value)
        {
            value = Value10;
            return IsValue10;
        }

        /// <summary>
        ///
        /// </summary>
        public T10 PickValue10() => Value10 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value10' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T11? Value11 { get; init; }
#else
        public T11? Value11 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value11))]
#endif
        public bool IsValue11 => Value11 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue11(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T11? value)
        {
            value = Value11;
            return IsValue11;
        }

        /// <summary>
        ///
        /// </summary>
        public T11 PickValue11() => Value11 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value11' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T12? Value12 { get; init; }
#else
        public T12? Value12 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value12))]
#endif
        public bool IsValue12 => Value12 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue12(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T12? value)
        {
            value = Value12;
            return IsValue12;
        }

        /// <summary>
        ///
        /// </summary>
        public T12 PickValue12() => Value12 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value12' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T13? Value13 { get; init; }
#else
        public T13? Value13 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value13))]
#endif
        public bool IsValue13 => Value13 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue13(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T13? value)
        {
            value = Value13;
            return IsValue13;
        }

        /// <summary>
        ///
        /// </summary>
        public T13 PickValue13() => Value13 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value13' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T14? Value14 { get; init; }
#else
        public T14? Value14 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value14))]
#endif
        public bool IsValue14 => Value14 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue14(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T14? value)
        {
            value = Value14;
            return IsValue14;
        }

        /// <summary>
        ///
        /// </summary>
        public T14 PickValue14() => Value14 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value14' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T15? Value15 { get; init; }
#else
        public T15? Value15 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value15))]
#endif
        public bool IsValue15 => Value15 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue15(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T15? value)
        {
            value = Value15;
            return IsValue15;
        }

        /// <summary>
        ///
        /// </summary>
        public T15 PickValue15() => Value15 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value15' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T16? Value16 { get; init; }
#else
        public T16? Value16 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value16))]
#endif
        public bool IsValue16 => Value16 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue16(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T16? value)
        {
            value = Value16;
            return IsValue16;
        }

        /// <summary>
        ///
        /// </summary>
        public T16 PickValue16() => Value16 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value16' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T17? Value17 { get; init; }
#else
        public T17? Value17 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value17))]
#endif
        public bool IsValue17 => Value17 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue17(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T17? value)
        {
            value = Value17;
            return IsValue17;
        }

        /// <summary>
        ///
        /// </summary>
        public T17 PickValue17() => Value17 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value17' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T18? Value18 { get; init; }
#else
        public T18? Value18 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value18))]
#endif
        public bool IsValue18 => Value18 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue18(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T18? value)
        {
            value = Value18;
            return IsValue18;
        }

        /// <summary>
        ///
        /// </summary>
        public T18 PickValue18() => Value18 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value18' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T19? Value19 { get; init; }
#else
        public T19? Value19 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value19))]
#endif
        public bool IsValue19 => Value19 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue19(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T19? value)
        {
            value = Value19;
            return IsValue19;
        }

        /// <summary>
        ///
        /// </summary>
        public T19 PickValue19() => Value19 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value19' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T20? Value20 { get; init; }
#else
        public T20? Value20 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value20))]
#endif
        public bool IsValue20 => Value20 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue20(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T20? value)
        {
            value = Value20;
            return IsValue20;
        }

        /// <summary>
        ///
        /// </summary>
        public T20 PickValue20() => Value20 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value20' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T21? Value21 { get; init; }
#else
        public T21? Value21 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value21))]
#endif
        public bool IsValue21 => Value21 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue21(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T21? value)
        {
            value = Value21;
            return IsValue21;
        }

        /// <summary>
        ///
        /// </summary>
        public T21 PickValue21() => Value21 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value21' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T22? Value22 { get; init; }
#else
        public T22? Value22 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value22))]
#endif
        public bool IsValue22 => Value22 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue22(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T22? value)
        {
            value = Value22;
            return IsValue22;
        }

        /// <summary>
        ///
        /// </summary>
        public T22 PickValue22() => Value22 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value22' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T23? Value23 { get; init; }
#else
        public T23? Value23 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value23))]
#endif
        public bool IsValue23 => Value23 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue23(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T23? value)
        {
            value = Value23;
            return IsValue23;
        }

        /// <summary>
        ///
        /// </summary>
        public T23 PickValue23() => Value23 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value23' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T24? Value24 { get; init; }
#else
        public T24? Value24 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value24))]
#endif
        public bool IsValue24 => Value24 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue24(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T24? value)
        {
            value = Value24;
            return IsValue24;
        }

        /// <summary>
        ///
        /// </summary>
        public T24 PickValue24() => Value24 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value24' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T25? Value25 { get; init; }
#else
        public T25? Value25 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value25))]
#endif
        public bool IsValue25 => Value25 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue25(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T25? value)
        {
            value = Value25;
            return IsValue25;
        }

        /// <summary>
        ///
        /// </summary>
        public T25 PickValue25() => Value25 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value25' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T26? Value26 { get; init; }
#else
        public T26? Value26 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value26))]
#endif
        public bool IsValue26 => Value26 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue26(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T26? value)
        {
            value = Value26;
            return IsValue26;
        }

        /// <summary>
        ///
        /// </summary>
        public T26 PickValue26() => Value26 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value26' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T27? Value27 { get; init; }
#else
        public T27? Value27 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value27))]
#endif
        public bool IsValue27 => Value27 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue27(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T27? value)
        {
            value = Value27;
            return IsValue27;
        }

        /// <summary>
        ///
        /// </summary>
        public T27 PickValue27() => Value27 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value27' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T28? Value28 { get; init; }
#else
        public T28? Value28 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value28))]
#endif
        public bool IsValue28 => Value28 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue28(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T28? value)
        {
            value = Value28;
            return IsValue28;
        }

        /// <summary>
        ///
        /// </summary>
        public T28 PickValue28() => Value28 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value28' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T29? Value29 { get; init; }
#else
        public T29? Value29 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value29))]
#endif
        public bool IsValue29 => Value29 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue29(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T29? value)
        {
            value = Value29;
            return IsValue29;
        }

        /// <summary>
        ///
        /// </summary>
        public T29 PickValue29() => Value29 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value29' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T30? Value30 { get; init; }
#else
        public T30? Value30 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value30))]
#endif
        public bool IsValue30 => Value30 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue30(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T30? value)
        {
            value = Value30;
            return IsValue30;
        }

        /// <summary>
        ///
        /// </summary>
        public T30 PickValue30() => Value30 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value30' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T31? Value31 { get; init; }
#else
        public T31? Value31 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value31))]
#endif
        public bool IsValue31 => Value31 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue31(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T31? value)
        {
            value = Value31;
            return IsValue31;
        }

        /// <summary>
        ///
        /// </summary>
        public T31 PickValue31() => Value31 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value31' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T32? Value32 { get; init; }
#else
        public T32? Value32 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value32))]
#endif
        public bool IsValue32 => Value32 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue32(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T32? value)
        {
            value = Value32;
            return IsValue32;
        }

        /// <summary>
        ///
        /// </summary>
        public T32 PickValue32() => Value32 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value32' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T33? Value33 { get; init; }
#else
        public T33? Value33 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value33))]
#endif
        public bool IsValue33 => Value33 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue33(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T33? value)
        {
            value = Value33;
            return IsValue33;
        }

        /// <summary>
        ///
        /// </summary>
        public T33 PickValue33() => Value33 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value33' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T34? Value34 { get; init; }
#else
        public T34? Value34 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value34))]
#endif
        public bool IsValue34 => Value34 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue34(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T34? value)
        {
            value = Value34;
            return IsValue34;
        }

        /// <summary>
        ///
        /// </summary>
        public T34 PickValue34() => Value34 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value34' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public T35? Value35 { get; init; }
#else
        public T35? Value35 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Value35))]
#endif
        public bool IsValue35 => Value35 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickValue35(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out T35? value)
        {
            value = Value35;
            return IsValue35;
        }

        /// <summary>
        ///
        /// </summary>
        public T35 PickValue35() => Value35 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Value35' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T1 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T1?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T1?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value1;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T1? value)
        {
            Value1 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue1(T1? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T2 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T2?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value2;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T2? value)
        {
            Value2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue2(T2? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T3 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T3?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T3?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value3;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T3? value)
        {
            Value3 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue3(T3? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T4 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T4?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T4?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value4;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T4? value)
        {
            Value4 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue4(T4? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T5 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T5?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T5?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value5;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T5? value)
        {
            Value5 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue5(T5? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T6 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T6?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T6?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value6;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T6? value)
        {
            Value6 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue6(T6? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T7 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T7?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T7?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value7;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T7? value)
        {
            Value7 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue7(T7? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T8 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T8?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T8?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value8;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T8? value)
        {
            Value8 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue8(T8? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T9 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T9?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T9?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value9;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T9? value)
        {
            Value9 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue9(T9? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T10 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T10?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T10?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value10;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T10? value)
        {
            Value10 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue10(T10? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T11 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T11?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T11?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value11;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T11? value)
        {
            Value11 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue11(T11? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T12 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T12?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T12?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value12;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T12? value)
        {
            Value12 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue12(T12? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T13 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T13?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T13?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value13;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T13? value)
        {
            Value13 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue13(T13? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T14 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T14?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T14?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value14;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T14? value)
        {
            Value14 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue14(T14? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T15 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T15?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T15?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value15;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T15? value)
        {
            Value15 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue15(T15? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T16 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T16?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T16?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value16;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T16? value)
        {
            Value16 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue16(T16? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T17 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T17?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T17?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value17;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T17? value)
        {
            Value17 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue17(T17? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T18 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T18?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T18?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value18;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T18? value)
        {
            Value18 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue18(T18? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T19 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T19?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T19?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value19;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T19? value)
        {
            Value19 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue19(T19? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T20 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T20?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T20?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value20;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T20? value)
        {
            Value20 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue20(T20? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T21 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T21?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T21?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value21;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T21? value)
        {
            Value21 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue21(T21? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T22 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T22?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T22?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value22;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T22? value)
        {
            Value22 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue22(T22? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T23 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T23?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T23?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value23;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T23? value)
        {
            Value23 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue23(T23? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T24 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T24?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T24?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value24;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T24? value)
        {
            Value24 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue24(T24? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T25 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T25?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T25?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value25;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T25? value)
        {
            Value25 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue25(T25? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T26 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T26?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T26?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value26;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T26? value)
        {
            Value26 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue26(T26? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T27 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T27?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T27?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value27;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T27? value)
        {
            Value27 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue27(T27? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T28 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T28?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T28?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value28;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T28? value)
        {
            Value28 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue28(T28? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T29 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T29?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T29?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value29;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T29? value)
        {
            Value29 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue29(T29? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T30 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T30?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T30?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value30;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T30? value)
        {
            Value30 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue30(T30? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T31 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T31?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T31?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value31;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T31? value)
        {
            Value31 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue31(T31? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T32 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T32?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T32?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value32;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T32? value)
        {
            Value32 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue32(T32? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T33 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T33?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T33?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value33;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T33? value)
        {
            Value33 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue33(T33? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T34 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T34?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T34?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value34;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T34? value)
        {
            Value34 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue34(T34? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(T35 value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>((T35?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator T35?(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> @this) => @this.Value35;

        /// <summary>
        ///
        /// </summary>
        public AnyOf(T35? value)
        {
            Value35 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> FromValue35(T35? value) => new AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>(value);

        /// <summary>
        ///
        /// </summary>
        public AnyOf(
            T1? value1,
            T2? value2,
            T3? value3,
            T4? value4,
            T5? value5,
            T6? value6,
            T7? value7,
            T8? value8,
            T9? value9,
            T10? value10,
            T11? value11,
            T12? value12,
            T13? value13,
            T14? value14,
            T15? value15,
            T16? value16,
            T17? value17,
            T18? value18,
            T19? value19,
            T20? value20,
            T21? value21,
            T22? value22,
            T23? value23,
            T24? value24,
            T25? value25,
            T26? value26,
            T27? value27,
            T28? value28,
            T29? value29,
            T30? value30,
            T31? value31,
            T32? value32,
            T33? value33,
            T34? value34,
            T35? value35
            )
        {
            Value1 = value1;
            Value2 = value2;
            Value3 = value3;
            Value4 = value4;
            Value5 = value5;
            Value6 = value6;
            Value7 = value7;
            Value8 = value8;
            Value9 = value9;
            Value10 = value10;
            Value11 = value11;
            Value12 = value12;
            Value13 = value13;
            Value14 = value14;
            Value15 = value15;
            Value16 = value16;
            Value17 = value17;
            Value18 = value18;
            Value19 = value19;
            Value20 = value20;
            Value21 = value21;
            Value22 = value22;
            Value23 = value23;
            Value24 = value24;
            Value25 = value25;
            Value26 = value26;
            Value27 = value27;
            Value28 = value28;
            Value29 = value29;
            Value30 = value30;
            Value31 = value31;
            Value32 = value32;
            Value33 = value33;
            Value34 = value34;
            Value35 = value35;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Value35 as object ??
            Value34 as object ??
            Value33 as object ??
            Value32 as object ??
            Value31 as object ??
            Value30 as object ??
            Value29 as object ??
            Value28 as object ??
            Value27 as object ??
            Value26 as object ??
            Value25 as object ??
            Value24 as object ??
            Value23 as object ??
            Value22 as object ??
            Value21 as object ??
            Value20 as object ??
            Value19 as object ??
            Value18 as object ??
            Value17 as object ??
            Value16 as object ??
            Value15 as object ??
            Value14 as object ??
            Value13 as object ??
            Value12 as object ??
            Value11 as object ??
            Value10 as object ??
            Value9 as object ??
            Value8 as object ??
            Value7 as object ??
            Value6 as object ??
            Value5 as object ??
            Value4 as object ??
            Value3 as object ??
            Value2 as object ??
            Value1 as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Value1?.ToString() ??
            Value2?.ToString() ??
            Value3?.ToString() ??
            Value4?.ToString() ??
            Value5?.ToString() ??
            Value6?.ToString() ??
            Value7?.ToString() ??
            Value8?.ToString() ??
            Value9?.ToString() ??
            Value10?.ToString() ??
            Value11?.ToString() ??
            Value12?.ToString() ??
            Value13?.ToString() ??
            Value14?.ToString() ??
            Value15?.ToString() ??
            Value16?.ToString() ??
            Value17?.ToString() ??
            Value18?.ToString() ??
            Value19?.ToString() ??
            Value20?.ToString() ??
            Value21?.ToString() ??
            Value22?.ToString() ??
            Value23?.ToString() ??
            Value24?.ToString() ??
            Value25?.ToString() ??
            Value26?.ToString() ??
            Value27?.ToString() ??
            Value28?.ToString() ??
            Value29?.ToString() ??
            Value30?.ToString() ??
            Value31?.ToString() ??
            Value32?.ToString() ??
            Value33?.ToString() ??
            Value34?.ToString() ??
            Value35?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsValue1 || IsValue2 || IsValue3 || IsValue4 || IsValue5 || IsValue6 || IsValue7 || IsValue8 || IsValue9 || IsValue10 || IsValue11 || IsValue12 || IsValue13 || IsValue14 || IsValue15 || IsValue16 || IsValue17 || IsValue18 || IsValue19 || IsValue20 || IsValue21 || IsValue22 || IsValue23 || IsValue24 || IsValue25 || IsValue26 || IsValue27 || IsValue28 || IsValue29 || IsValue30 || IsValue31 || IsValue32 || IsValue33 || IsValue34 || IsValue35;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<T1, TResult>? value1 = null,
            global::System.Func<T2, TResult>? value2 = null,
            global::System.Func<T3, TResult>? value3 = null,
            global::System.Func<T4, TResult>? value4 = null,
            global::System.Func<T5, TResult>? value5 = null,
            global::System.Func<T6, TResult>? value6 = null,
            global::System.Func<T7, TResult>? value7 = null,
            global::System.Func<T8, TResult>? value8 = null,
            global::System.Func<T9, TResult>? value9 = null,
            global::System.Func<T10, TResult>? value10 = null,
            global::System.Func<T11, TResult>? value11 = null,
            global::System.Func<T12, TResult>? value12 = null,
            global::System.Func<T13, TResult>? value13 = null,
            global::System.Func<T14, TResult>? value14 = null,
            global::System.Func<T15, TResult>? value15 = null,
            global::System.Func<T16, TResult>? value16 = null,
            global::System.Func<T17, TResult>? value17 = null,
            global::System.Func<T18, TResult>? value18 = null,
            global::System.Func<T19, TResult>? value19 = null,
            global::System.Func<T20, TResult>? value20 = null,
            global::System.Func<T21, TResult>? value21 = null,
            global::System.Func<T22, TResult>? value22 = null,
            global::System.Func<T23, TResult>? value23 = null,
            global::System.Func<T24, TResult>? value24 = null,
            global::System.Func<T25, TResult>? value25 = null,
            global::System.Func<T26, TResult>? value26 = null,
            global::System.Func<T27, TResult>? value27 = null,
            global::System.Func<T28, TResult>? value28 = null,
            global::System.Func<T29, TResult>? value29 = null,
            global::System.Func<T30, TResult>? value30 = null,
            global::System.Func<T31, TResult>? value31 = null,
            global::System.Func<T32, TResult>? value32 = null,
            global::System.Func<T33, TResult>? value33 = null,
            global::System.Func<T34, TResult>? value34 = null,
            global::System.Func<T35, TResult>? value35 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Value1 is { } __value0 && value1 != null)
            {
                return value1(__value0);
            }
            else if (Value2 is { } __value1 && value2 != null)
            {
                return value2(__value1);
            }
            else if (Value3 is { } __value2 && value3 != null)
            {
                return value3(__value2);
            }
            else if (Value4 is { } __value3 && value4 != null)
            {
                return value4(__value3);
            }
            else if (Value5 is { } __value4 && value5 != null)
            {
                return value5(__value4);
            }
            else if (Value6 is { } __value5 && value6 != null)
            {
                return value6(__value5);
            }
            else if (Value7 is { } __value6 && value7 != null)
            {
                return value7(__value6);
            }
            else if (Value8 is { } __value7 && value8 != null)
            {
                return value8(__value7);
            }
            else if (Value9 is { } __value8 && value9 != null)
            {
                return value9(__value8);
            }
            else if (Value10 is { } __value9 && value10 != null)
            {
                return value10(__value9);
            }
            else if (Value11 is { } __value10 && value11 != null)
            {
                return value11(__value10);
            }
            else if (Value12 is { } __value11 && value12 != null)
            {
                return value12(__value11);
            }
            else if (Value13 is { } __value12 && value13 != null)
            {
                return value13(__value12);
            }
            else if (Value14 is { } __value13 && value14 != null)
            {
                return value14(__value13);
            }
            else if (Value15 is { } __value14 && value15 != null)
            {
                return value15(__value14);
            }
            else if (Value16 is { } __value15 && value16 != null)
            {
                return value16(__value15);
            }
            else if (Value17 is { } __value16 && value17 != null)
            {
                return value17(__value16);
            }
            else if (Value18 is { } __value17 && value18 != null)
            {
                return value18(__value17);
            }
            else if (Value19 is { } __value18 && value19 != null)
            {
                return value19(__value18);
            }
            else if (Value20 is { } __value19 && value20 != null)
            {
                return value20(__value19);
            }
            else if (Value21 is { } __value20 && value21 != null)
            {
                return value21(__value20);
            }
            else if (Value22 is { } __value21 && value22 != null)
            {
                return value22(__value21);
            }
            else if (Value23 is { } __value22 && value23 != null)
            {
                return value23(__value22);
            }
            else if (Value24 is { } __value23 && value24 != null)
            {
                return value24(__value23);
            }
            else if (Value25 is { } __value24 && value25 != null)
            {
                return value25(__value24);
            }
            else if (Value26 is { } __value25 && value26 != null)
            {
                return value26(__value25);
            }
            else if (Value27 is { } __value26 && value27 != null)
            {
                return value27(__value26);
            }
            else if (Value28 is { } __value27 && value28 != null)
            {
                return value28(__value27);
            }
            else if (Value29 is { } __value28 && value29 != null)
            {
                return value29(__value28);
            }
            else if (Value30 is { } __value29 && value30 != null)
            {
                return value30(__value29);
            }
            else if (Value31 is { } __value30 && value31 != null)
            {
                return value31(__value30);
            }
            else if (Value32 is { } __value31 && value32 != null)
            {
                return value32(__value31);
            }
            else if (Value33 is { } __value32 && value33 != null)
            {
                return value33(__value32);
            }
            else if (Value34 is { } __value33 && value34 != null)
            {
                return value34(__value33);
            }
            else if (Value35 is { } __value34 && value35 != null)
            {
                return value35(__value34);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<T1>? value1 = null,

            global::System.Action<T2>? value2 = null,

            global::System.Action<T3>? value3 = null,

            global::System.Action<T4>? value4 = null,

            global::System.Action<T5>? value5 = null,

            global::System.Action<T6>? value6 = null,

            global::System.Action<T7>? value7 = null,

            global::System.Action<T8>? value8 = null,

            global::System.Action<T9>? value9 = null,

            global::System.Action<T10>? value10 = null,

            global::System.Action<T11>? value11 = null,

            global::System.Action<T12>? value12 = null,

            global::System.Action<T13>? value13 = null,

            global::System.Action<T14>? value14 = null,

            global::System.Action<T15>? value15 = null,

            global::System.Action<T16>? value16 = null,

            global::System.Action<T17>? value17 = null,

            global::System.Action<T18>? value18 = null,

            global::System.Action<T19>? value19 = null,

            global::System.Action<T20>? value20 = null,

            global::System.Action<T21>? value21 = null,

            global::System.Action<T22>? value22 = null,

            global::System.Action<T23>? value23 = null,

            global::System.Action<T24>? value24 = null,

            global::System.Action<T25>? value25 = null,

            global::System.Action<T26>? value26 = null,

            global::System.Action<T27>? value27 = null,

            global::System.Action<T28>? value28 = null,

            global::System.Action<T29>? value29 = null,

            global::System.Action<T30>? value30 = null,

            global::System.Action<T31>? value31 = null,

            global::System.Action<T32>? value32 = null,

            global::System.Action<T33>? value33 = null,

            global::System.Action<T34>? value34 = null,

            global::System.Action<T35>? value35 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Value1 is { } __value0)
            {
                value1?.Invoke(__value0);
            }
            else if (Value2 is { } __value1)
            {
                value2?.Invoke(__value1);
            }
            else if (Value3 is { } __value2)
            {
                value3?.Invoke(__value2);
            }
            else if (Value4 is { } __value3)
            {
                value4?.Invoke(__value3);
            }
            else if (Value5 is { } __value4)
            {
                value5?.Invoke(__value4);
            }
            else if (Value6 is { } __value5)
            {
                value6?.Invoke(__value5);
            }
            else if (Value7 is { } __value6)
            {
                value7?.Invoke(__value6);
            }
            else if (Value8 is { } __value7)
            {
                value8?.Invoke(__value7);
            }
            else if (Value9 is { } __value8)
            {
                value9?.Invoke(__value8);
            }
            else if (Value10 is { } __value9)
            {
                value10?.Invoke(__value9);
            }
            else if (Value11 is { } __value10)
            {
                value11?.Invoke(__value10);
            }
            else if (Value12 is { } __value11)
            {
                value12?.Invoke(__value11);
            }
            else if (Value13 is { } __value12)
            {
                value13?.Invoke(__value12);
            }
            else if (Value14 is { } __value13)
            {
                value14?.Invoke(__value13);
            }
            else if (Value15 is { } __value14)
            {
                value15?.Invoke(__value14);
            }
            else if (Value16 is { } __value15)
            {
                value16?.Invoke(__value15);
            }
            else if (Value17 is { } __value16)
            {
                value17?.Invoke(__value16);
            }
            else if (Value18 is { } __value17)
            {
                value18?.Invoke(__value17);
            }
            else if (Value19 is { } __value18)
            {
                value19?.Invoke(__value18);
            }
            else if (Value20 is { } __value19)
            {
                value20?.Invoke(__value19);
            }
            else if (Value21 is { } __value20)
            {
                value21?.Invoke(__value20);
            }
            else if (Value22 is { } __value21)
            {
                value22?.Invoke(__value21);
            }
            else if (Value23 is { } __value22)
            {
                value23?.Invoke(__value22);
            }
            else if (Value24 is { } __value23)
            {
                value24?.Invoke(__value23);
            }
            else if (Value25 is { } __value24)
            {
                value25?.Invoke(__value24);
            }
            else if (Value26 is { } __value25)
            {
                value26?.Invoke(__value25);
            }
            else if (Value27 is { } __value26)
            {
                value27?.Invoke(__value26);
            }
            else if (Value28 is { } __value27)
            {
                value28?.Invoke(__value27);
            }
            else if (Value29 is { } __value28)
            {
                value29?.Invoke(__value28);
            }
            else if (Value30 is { } __value29)
            {
                value30?.Invoke(__value29);
            }
            else if (Value31 is { } __value30)
            {
                value31?.Invoke(__value30);
            }
            else if (Value32 is { } __value31)
            {
                value32?.Invoke(__value31);
            }
            else if (Value33 is { } __value32)
            {
                value33?.Invoke(__value32);
            }
            else if (Value34 is { } __value33)
            {
                value34?.Invoke(__value33);
            }
            else if (Value35 is { } __value34)
            {
                value35?.Invoke(__value34);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<T1>? value1 = null,
            global::System.Action<T2>? value2 = null,
            global::System.Action<T3>? value3 = null,
            global::System.Action<T4>? value4 = null,
            global::System.Action<T5>? value5 = null,
            global::System.Action<T6>? value6 = null,
            global::System.Action<T7>? value7 = null,
            global::System.Action<T8>? value8 = null,
            global::System.Action<T9>? value9 = null,
            global::System.Action<T10>? value10 = null,
            global::System.Action<T11>? value11 = null,
            global::System.Action<T12>? value12 = null,
            global::System.Action<T13>? value13 = null,
            global::System.Action<T14>? value14 = null,
            global::System.Action<T15>? value15 = null,
            global::System.Action<T16>? value16 = null,
            global::System.Action<T17>? value17 = null,
            global::System.Action<T18>? value18 = null,
            global::System.Action<T19>? value19 = null,
            global::System.Action<T20>? value20 = null,
            global::System.Action<T21>? value21 = null,
            global::System.Action<T22>? value22 = null,
            global::System.Action<T23>? value23 = null,
            global::System.Action<T24>? value24 = null,
            global::System.Action<T25>? value25 = null,
            global::System.Action<T26>? value26 = null,
            global::System.Action<T27>? value27 = null,
            global::System.Action<T28>? value28 = null,
            global::System.Action<T29>? value29 = null,
            global::System.Action<T30>? value30 = null,
            global::System.Action<T31>? value31 = null,
            global::System.Action<T32>? value32 = null,
            global::System.Action<T33>? value33 = null,
            global::System.Action<T34>? value34 = null,
            global::System.Action<T35>? value35 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Value1 is { } __value0)
            {
                value1?.Invoke(__value0);
            }
            else if (Value2 is { } __value1)
            {
                value2?.Invoke(__value1);
            }
            else if (Value3 is { } __value2)
            {
                value3?.Invoke(__value2);
            }
            else if (Value4 is { } __value3)
            {
                value4?.Invoke(__value3);
            }
            else if (Value5 is { } __value4)
            {
                value5?.Invoke(__value4);
            }
            else if (Value6 is { } __value5)
            {
                value6?.Invoke(__value5);
            }
            else if (Value7 is { } __value6)
            {
                value7?.Invoke(__value6);
            }
            else if (Value8 is { } __value7)
            {
                value8?.Invoke(__value7);
            }
            else if (Value9 is { } __value8)
            {
                value9?.Invoke(__value8);
            }
            else if (Value10 is { } __value9)
            {
                value10?.Invoke(__value9);
            }
            else if (Value11 is { } __value10)
            {
                value11?.Invoke(__value10);
            }
            else if (Value12 is { } __value11)
            {
                value12?.Invoke(__value11);
            }
            else if (Value13 is { } __value12)
            {
                value13?.Invoke(__value12);
            }
            else if (Value14 is { } __value13)
            {
                value14?.Invoke(__value13);
            }
            else if (Value15 is { } __value14)
            {
                value15?.Invoke(__value14);
            }
            else if (Value16 is { } __value15)
            {
                value16?.Invoke(__value15);
            }
            else if (Value17 is { } __value16)
            {
                value17?.Invoke(__value16);
            }
            else if (Value18 is { } __value17)
            {
                value18?.Invoke(__value17);
            }
            else if (Value19 is { } __value18)
            {
                value19?.Invoke(__value18);
            }
            else if (Value20 is { } __value19)
            {
                value20?.Invoke(__value19);
            }
            else if (Value21 is { } __value20)
            {
                value21?.Invoke(__value20);
            }
            else if (Value22 is { } __value21)
            {
                value22?.Invoke(__value21);
            }
            else if (Value23 is { } __value22)
            {
                value23?.Invoke(__value22);
            }
            else if (Value24 is { } __value23)
            {
                value24?.Invoke(__value23);
            }
            else if (Value25 is { } __value24)
            {
                value25?.Invoke(__value24);
            }
            else if (Value26 is { } __value25)
            {
                value26?.Invoke(__value25);
            }
            else if (Value27 is { } __value26)
            {
                value27?.Invoke(__value26);
            }
            else if (Value28 is { } __value27)
            {
                value28?.Invoke(__value27);
            }
            else if (Value29 is { } __value28)
            {
                value29?.Invoke(__value28);
            }
            else if (Value30 is { } __value29)
            {
                value30?.Invoke(__value29);
            }
            else if (Value31 is { } __value30)
            {
                value31?.Invoke(__value30);
            }
            else if (Value32 is { } __value31)
            {
                value32?.Invoke(__value31);
            }
            else if (Value33 is { } __value32)
            {
                value33?.Invoke(__value32);
            }
            else if (Value34 is { } __value33)
            {
                value34?.Invoke(__value33);
            }
            else if (Value35 is { } __value34)
            {
                value35?.Invoke(__value34);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Value1,
                typeof(T1),
                Value2,
                typeof(T2),
                Value3,
                typeof(T3),
                Value4,
                typeof(T4),
                Value5,
                typeof(T5),
                Value6,
                typeof(T6),
                Value7,
                typeof(T7),
                Value8,
                typeof(T8),
                Value9,
                typeof(T9),
                Value10,
                typeof(T10),
                Value11,
                typeof(T11),
                Value12,
                typeof(T12),
                Value13,
                typeof(T13),
                Value14,
                typeof(T14),
                Value15,
                typeof(T15),
                Value16,
                typeof(T16),
                Value17,
                typeof(T17),
                Value18,
                typeof(T18),
                Value19,
                typeof(T19),
                Value20,
                typeof(T20),
                Value21,
                typeof(T21),
                Value22,
                typeof(T22),
                Value23,
                typeof(T23),
                Value24,
                typeof(T24),
                Value25,
                typeof(T25),
                Value26,
                typeof(T26),
                Value27,
                typeof(T27),
                Value28,
                typeof(T28),
                Value29,
                typeof(T29),
                Value30,
                typeof(T30),
                Value31,
                typeof(T31),
                Value32,
                typeof(T32),
                Value33,
                typeof(T33),
                Value34,
                typeof(T34),
                Value35,
                typeof(T35),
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
        public bool Equals(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<T1?>.Default.Equals(Value1, other.Value1) &&
                global::System.Collections.Generic.EqualityComparer<T2?>.Default.Equals(Value2, other.Value2) &&
                global::System.Collections.Generic.EqualityComparer<T3?>.Default.Equals(Value3, other.Value3) &&
                global::System.Collections.Generic.EqualityComparer<T4?>.Default.Equals(Value4, other.Value4) &&
                global::System.Collections.Generic.EqualityComparer<T5?>.Default.Equals(Value5, other.Value5) &&
                global::System.Collections.Generic.EqualityComparer<T6?>.Default.Equals(Value6, other.Value6) &&
                global::System.Collections.Generic.EqualityComparer<T7?>.Default.Equals(Value7, other.Value7) &&
                global::System.Collections.Generic.EqualityComparer<T8?>.Default.Equals(Value8, other.Value8) &&
                global::System.Collections.Generic.EqualityComparer<T9?>.Default.Equals(Value9, other.Value9) &&
                global::System.Collections.Generic.EqualityComparer<T10?>.Default.Equals(Value10, other.Value10) &&
                global::System.Collections.Generic.EqualityComparer<T11?>.Default.Equals(Value11, other.Value11) &&
                global::System.Collections.Generic.EqualityComparer<T12?>.Default.Equals(Value12, other.Value12) &&
                global::System.Collections.Generic.EqualityComparer<T13?>.Default.Equals(Value13, other.Value13) &&
                global::System.Collections.Generic.EqualityComparer<T14?>.Default.Equals(Value14, other.Value14) &&
                global::System.Collections.Generic.EqualityComparer<T15?>.Default.Equals(Value15, other.Value15) &&
                global::System.Collections.Generic.EqualityComparer<T16?>.Default.Equals(Value16, other.Value16) &&
                global::System.Collections.Generic.EqualityComparer<T17?>.Default.Equals(Value17, other.Value17) &&
                global::System.Collections.Generic.EqualityComparer<T18?>.Default.Equals(Value18, other.Value18) &&
                global::System.Collections.Generic.EqualityComparer<T19?>.Default.Equals(Value19, other.Value19) &&
                global::System.Collections.Generic.EqualityComparer<T20?>.Default.Equals(Value20, other.Value20) &&
                global::System.Collections.Generic.EqualityComparer<T21?>.Default.Equals(Value21, other.Value21) &&
                global::System.Collections.Generic.EqualityComparer<T22?>.Default.Equals(Value22, other.Value22) &&
                global::System.Collections.Generic.EqualityComparer<T23?>.Default.Equals(Value23, other.Value23) &&
                global::System.Collections.Generic.EqualityComparer<T24?>.Default.Equals(Value24, other.Value24) &&
                global::System.Collections.Generic.EqualityComparer<T25?>.Default.Equals(Value25, other.Value25) &&
                global::System.Collections.Generic.EqualityComparer<T26?>.Default.Equals(Value26, other.Value26) &&
                global::System.Collections.Generic.EqualityComparer<T27?>.Default.Equals(Value27, other.Value27) &&
                global::System.Collections.Generic.EqualityComparer<T28?>.Default.Equals(Value28, other.Value28) &&
                global::System.Collections.Generic.EqualityComparer<T29?>.Default.Equals(Value29, other.Value29) &&
                global::System.Collections.Generic.EqualityComparer<T30?>.Default.Equals(Value30, other.Value30) &&
                global::System.Collections.Generic.EqualityComparer<T31?>.Default.Equals(Value31, other.Value31) &&
                global::System.Collections.Generic.EqualityComparer<T32?>.Default.Equals(Value32, other.Value32) &&
                global::System.Collections.Generic.EqualityComparer<T33?>.Default.Equals(Value33, other.Value33) &&
                global::System.Collections.Generic.EqualityComparer<T34?>.Default.Equals(Value34, other.Value34) &&
                global::System.Collections.Generic.EqualityComparer<T35?>.Default.Equals(Value35, other.Value35)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> obj1, AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35>>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> obj1, AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is AnyOf<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16, T17, T18, T19, T20, T21, T22, T23, T24, T25, T26, T27, T28, T29, T30, T31, T32, T33, T34, T35> o && Equals(o);
        }
    }
}
