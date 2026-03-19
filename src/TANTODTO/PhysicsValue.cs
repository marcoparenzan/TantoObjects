using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace TANTODTO;

public struct PhysicsValue<TValue> : INumber<PhysicsValue<TValue>>
    where TValue : struct, INumber<TValue>
{
    private TValue value;
    private PhysicsUM um;

    public PhysicsValue(TValue value, PhysicsUM um)
    {
        this.value = value;
        this.um = um;
    }

    public TValue Value => value;
    public PhysicsUM UnitOfMeasure => um;

    // Deconstruct method for tuple support
    public void Deconstruct(out TValue value, out PhysicsUM unitOfMeasure)
    {
        value = this.value;
        unitOfMeasure = this.um;
    }

    public static PhysicsValue<TValue> One => new PhysicsValue<TValue>(TValue.One, default(PhysicsUM));
    public static int Radix => 2;
    public static PhysicsValue<TValue> Zero => new PhysicsValue<TValue>(TValue.Zero, default(PhysicsUM));
    public static PhysicsValue<TValue> AdditiveIdentity => Zero;
    public static PhysicsValue<TValue> MultiplicativeIdentity => One;

    public static PhysicsValue<TValue> Abs(PhysicsValue<TValue> value)
    {
        return new PhysicsValue<TValue>(TValue.Abs(value.value), value.um);
    }

    public static bool IsCanonical(PhysicsValue<TValue> value) => true;
    public static bool IsComplexNumber(PhysicsValue<TValue> value) => false;
    public static bool IsEvenInteger(PhysicsValue<TValue> value) => TValue.IsEvenInteger(value.value);
    public static bool IsFinite(PhysicsValue<TValue> value) => TValue.IsFinite(value.value);
    public static bool IsImaginaryNumber(PhysicsValue<TValue> value) => false;
    public static bool IsInfinity(PhysicsValue<TValue> value) => TValue.IsInfinity(value.value);
    public static bool IsInteger(PhysicsValue<TValue> value) => TValue.IsInteger(value.value);
    public static bool IsNaN(PhysicsValue<TValue> value) => TValue.IsNaN(value.value);
    public static bool IsNegative(PhysicsValue<TValue> value) => TValue.IsNegative(value.value);
    public static bool IsNegativeInfinity(PhysicsValue<TValue> value) => TValue.IsNegativeInfinity(value.value);
    public static bool IsNormal(PhysicsValue<TValue> value) => TValue.IsNormal(value.value);
    public static bool IsOddInteger(PhysicsValue<TValue> value) => TValue.IsOddInteger(value.value);
    public static bool IsPositive(PhysicsValue<TValue> value) => TValue.IsPositive(value.value);
    public static bool IsPositiveInfinity(PhysicsValue<TValue> value) => TValue.IsPositiveInfinity(value.value);
    public static bool IsRealNumber(PhysicsValue<TValue> value) => TValue.IsRealNumber(value.value);
    public static bool IsSubnormal(PhysicsValue<TValue> value) => TValue.IsSubnormal(value.value);
    public static bool IsZero(PhysicsValue<TValue> value) => TValue.IsZero(value.value);

    public static PhysicsValue<TValue> MaxMagnitude(PhysicsValue<TValue> x, PhysicsValue<TValue> y)
    {
        return new PhysicsValue<TValue>(TValue.MaxMagnitude(x.value, y.value), x.um);
    }

    public static PhysicsValue<TValue> MaxMagnitudeNumber(PhysicsValue<TValue> x, PhysicsValue<TValue> y)
    {
        return new PhysicsValue<TValue>(TValue.MaxMagnitudeNumber(x.value, y.value), x.um);
    }

    public static PhysicsValue<TValue> MinMagnitude(PhysicsValue<TValue> x, PhysicsValue<TValue> y)
    {
        return new PhysicsValue<TValue>(TValue.MinMagnitude(x.value, y.value), x.um);
    }

    public static PhysicsValue<TValue> MinMagnitudeNumber(PhysicsValue<TValue> x, PhysicsValue<TValue> y)
    {
        return new PhysicsValue<TValue>(TValue.MinMagnitudeNumber(x.value, y.value), x.um);
    }

    public static PhysicsValue<TValue> Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
    {
        var parsed = TValue.Parse(s, style, provider);
        return new PhysicsValue<TValue>(parsed, default(PhysicsUM));
    }

    public static PhysicsValue<TValue> Parse(string s, NumberStyles style, IFormatProvider? provider)
    {
        var parsed = TValue.Parse(s, style, provider);
        return new PhysicsValue<TValue>(parsed, default(PhysicsUM));
    }

    public static PhysicsValue<TValue> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
    {
        var parsed = TValue.Parse(s, provider);
        return new PhysicsValue<TValue>(parsed, default(PhysicsUM));
    }

    public static PhysicsValue<TValue> Parse(string s, IFormatProvider? provider)
    {
        var parsed = TValue.Parse(s, provider);
        return new PhysicsValue<TValue>(parsed, default(PhysicsUM));
    }

    public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out PhysicsValue<TValue> result) where TOther : INumberBase<TOther>
    {
        if (TValue.TryConvertFromChecked(value, out var tvalue))
        {
            result = new PhysicsValue<TValue>(tvalue, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out PhysicsValue<TValue> result) where TOther : INumberBase<TOther>
    {
        if (TValue.TryConvertFromSaturating(value, out var tvalue))
        {
            result = new PhysicsValue<TValue>(tvalue, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out PhysicsValue<TValue> result) where TOther : INumberBase<TOther>
    {
        if (TValue.TryConvertFromTruncating(value, out var tvalue))
        {
            result = new PhysicsValue<TValue>(tvalue, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryConvertToChecked<TOther>(PhysicsValue<TValue> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        return TOther.TryConvertFromChecked(value.value, out result);
    }

    public static bool TryConvertToSaturating<TOther>(PhysicsValue<TValue> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        return TOther.TryConvertFromSaturating(value.value, out result);
    }

    public static bool TryConvertToTruncating<TOther>(PhysicsValue<TValue> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
    {
        return TOther.TryConvertFromTruncating(value.value, out result);
    }

    public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out PhysicsValue<TValue> result)
    {
        if (TValue.TryParse(s, style, provider, out var parsed))
        {
            result = new PhysicsValue<TValue>(parsed, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out PhysicsValue<TValue> result)
    {
        if (TValue.TryParse(s, style, provider, out var parsed))
        {
            result = new PhysicsValue<TValue>(parsed, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out PhysicsValue<TValue> result)
    {
        if (TValue.TryParse(s, provider, out var parsed))
        {
            result = new PhysicsValue<TValue>(parsed, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out PhysicsValue<TValue> result)
    {
        if (TValue.TryParse(s, provider, out var parsed))
        {
            result = new PhysicsValue<TValue>(parsed, default(PhysicsUM));
            return true;
        }
        result = default;
        return false;
    }

    public int CompareTo(object? obj)
    {
        if (obj is PhysicsValue<TValue> other)
        {
            return CompareTo(other);
        }
        throw new ArgumentException($"Object must be of type {nameof(PhysicsValue<TValue>)}");
    }

    public int CompareTo(PhysicsValue<TValue> other)
    {
        return value.CompareTo(other.value);
    }

    public bool Equals(PhysicsValue<TValue> other)
    {
        return value.Equals(other.value) && EqualityComparer<PhysicsUM>.Default.Equals(um, other.um);
    }

    public override bool Equals(object? obj)
    {
        return obj is PhysicsValue<TValue> other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(value, um);
    }

    public override string ToString()
    {
        return $"{value} {um}";
    }

    public string ToString(string? format, IFormatProvider? formatProvider)
    {
        return $"{value.ToString(format, formatProvider)} {um}";
    }

    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        var valueStr = value.ToString(format.ToString(), provider);
        var umStr = um.ToString();
        var fullStr = $"{valueStr} {umStr}";

        if (fullStr.Length <= destination.Length)
        {
            fullStr.AsSpan().CopyTo(destination);
            charsWritten = fullStr.Length;
            return true;
        }

        charsWritten = 0;
        return false;
    }

    // Unary operators
    public static PhysicsValue<TValue> operator +(PhysicsValue<TValue> value)
    {
        return new PhysicsValue<TValue>(+value.value, value.um);
    }

    public static PhysicsValue<TValue> operator -(PhysicsValue<TValue> value)
    {
        return new PhysicsValue<TValue>(-value.value, value.um);
    }

    public static PhysicsValue<TValue> operator ++(PhysicsValue<TValue> value)
    {
        return new PhysicsValue<TValue>(value.value + TValue.One, value.um);
    }

    public static PhysicsValue<TValue> operator --(PhysicsValue<TValue> value)
    {
        return new PhysicsValue<TValue>(value.value - TValue.One, value.um);
    }

    // Binary arithmetic operators
    public static PhysicsValue<TValue> operator +(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot add numbers with different units of measure");
        }
        return new PhysicsValue<TValue>(left.value + right.value, left.um);
    }

    public static PhysicsValue<TValue> operator -(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot subtract numbers with different units of measure");
        }
        return new PhysicsValue<TValue>(left.value - right.value, left.um);
    }

    public static PhysicsValue<TValue> operator *(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        // Multiplication keeps the left unit
        return new PhysicsValue<TValue>(left.value * right.value, left.um);
    }

    public static PhysicsValue<TValue> operator /(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        // Division keeps the left unit
        return new PhysicsValue<TValue>(left.value / right.value, left.um);
    }

    public static PhysicsValue<TValue> operator %(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        return new PhysicsValue<TValue>(left.value % right.value, left.um);
    }

    // Comparison operators
    public static bool operator ==(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        return left.value == right.value && EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um);
    }

    public static bool operator !=(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        return !(left == right);
    }

    public static bool operator <(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot compare numbers with different units of measure");
        }
        return left.value < right.value;
    }

    public static bool operator >(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot compare numbers with different units of measure");
        }
        return left.value > right.value;
    }

    public static bool operator <=(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot compare numbers with different units of measure");
        }
        return left.value <= right.value;
    }

    public static bool operator >=(PhysicsValue<TValue> left, PhysicsValue<TValue> right)
    {
        if (!EqualityComparer<PhysicsUM>.Default.Equals(left.um, right.um))
        {
            throw new InvalidOperationException("Cannot compare numbers with different units of measure");
        }
        return left.value >= right.value;
    }

    // Conversion to underlying value
    public static explicit operator TValue(PhysicsValue<TValue> number) => number.value;

    // Conversion from underlying value (with default unit)
    public static implicit operator PhysicsValue<TValue>(TValue value) => new PhysicsValue<TValue>(value, default(PhysicsUM));

    // Implicit conversion from tuple
    public static implicit operator PhysicsValue<TValue>((TValue value, PhysicsUM unit) tuple) => new PhysicsValue<TValue>(tuple.value, tuple.unit);

    // Implicit conversion to tuple
    public static implicit operator (TValue value, PhysicsUM unit)(PhysicsValue<TValue> number) => (number.value, number.um);
}

// Example enum for units of measure
public enum LengthUnit
{
    Meter,
    Kilometer,
    Centimeter,
    Millimeter,
    Inch,
    Foot,
    Yard,
    Mile
}

public enum WeightUnit
{
    Gram,
    Kilogram,
    Milligram,
    Ton,
    Ounce,
    Pound
}

public enum TemperatureUnit
{
    Celsius,
    Fahrenheit,
    Kelvin
}
