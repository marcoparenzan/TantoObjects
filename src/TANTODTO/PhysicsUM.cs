using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TANTODTO;

/// <summary>
/// Universal Unit of Measure based on the 10 fundamental SI units.
/// Any unit can be expressed as a combination of these fundamental units with integer powers.
/// </summary>
public readonly struct PhysicsUM : IEquatable<PhysicsUM>
{
    // The 10 fundamental units with their powers
    public readonly int Length;        // meter (m)
    public readonly int Mass;          // kilogram (kg)
    public readonly int Time;          // second (s)
    public readonly int Current;       // ampere (A)
    public readonly int Temperature;   // kelvin (K)
    public readonly int Amount;        // mole (mol)
    public readonly int Luminosity;    // candela (cd)
    public readonly int Angle;         // radian (rad)
    public readonly int SolidAngle;    // steradian (sr)
    public readonly int Information;   // bit (bit)

    // Static registry of all known units - MUST be initialized before static readonly fields that use operators
    private static readonly Dictionary<PhysicsUM, PhysicsUM> KnownUnits = new Dictionary<PhysicsUM, PhysicsUM>();

    public PhysicsUM(
        int length = 0,
        int mass = 0,
        int time = 0,
        int current = 0,
        int temperature = 0,
        int amount = 0,
        int luminosity = 0,
        int angle = 0,
        int solidAngle = 0,
        int information = 0)
    {
        Length = length;
        Mass = mass;
        Time = time;
        Current = current;
        Temperature = temperature;
        Amount = amount;
        Luminosity = luminosity;
        Angle = angle;
        SolidAngle = solidAngle;
        Information = information;
    }

    // Fundamental SI Units
    public static readonly PhysicsUM Dimensionless = new PhysicsUM();
    public static readonly PhysicsUM Meter = new PhysicsUM(length: 1);
    public static readonly PhysicsUM Kilogram = new PhysicsUM(mass: 1);
    public static readonly PhysicsUM Second = new PhysicsUM(time: 1);
    public static readonly PhysicsUM Ampere = new PhysicsUM(current: 1);
    public static readonly PhysicsUM Kelvin = new PhysicsUM(temperature: 1);
    public static readonly PhysicsUM Mole = new PhysicsUM(amount: 1);
    public static readonly PhysicsUM Candela = new PhysicsUM(luminosity: 1);
    public static readonly PhysicsUM Radian = new PhysicsUM(angle: 1);
    public static readonly PhysicsUM Steradian = new PhysicsUM(solidAngle: 1);
    public static readonly PhysicsUM Bit = new PhysicsUM(information: 1);

    // Derived SI Units - Mechanical
    public static readonly PhysicsUM Hertz = new PhysicsUM(time: -1);                                    // Hz = s^-1
    public static readonly PhysicsUM MeterPerSecond = Meter / Second;                                      // m/s
    public static readonly PhysicsUM MeterPerSecondSquared = Meter / (Second * Second);                   // m/s^2
    public static readonly PhysicsUM Newton = Kilogram * Meter / (Second * Second);                       // N = kg·m·s^-2
    public static readonly PhysicsUM Pascal = Newton / (Meter * Meter);                                   // Pa = N/m^2 = kg·m^-1·s^-2
    public static readonly PhysicsUM Joule = Newton * Meter;                                              // J = N·m = kg·m^2·s^-2
    public static readonly PhysicsUM Watt = Joule / Second;                                               // W = J/s = kg·m^2·s^-3

    // Derived SI Units - Electromagnetic
    public static readonly PhysicsUM Coulomb = Ampere * Second;                                           // C = A·s
    public static readonly PhysicsUM Volt = Watt / Ampere;                                                // V = W/A = kg·m^2·s^-3·A^-1
    public static readonly PhysicsUM Farad = Coulomb / Volt;                                              // F = C/V = kg^-1·m^-2·s^4·A^2
    public static readonly PhysicsUM Ohm = Volt / Ampere;                                                 // Ω = V/A = kg·m^2·s^-3·A^-2
    public static readonly PhysicsUM Siemens = Ampere / Volt;                                             // S = A/V = kg^-1·m^-2·s^3·A^2
    public static readonly PhysicsUM Weber = Volt * Second;                                               // Wb = V·s = kg·m^2·s^-2·A^-1
    public static readonly PhysicsUM Tesla = Weber / (Meter * Meter);                                     // T = Wb/m^2 = kg·s^-2·A^-1
    public static readonly PhysicsUM Henry = Weber / Ampere;                                              // H = Wb/A = kg·m^2·s^-2·A^-2

    // Derived SI Units - Light and Radiation
    public static readonly PhysicsUM Lumen = Candela * Steradian;                                         // lm = cd·sr
    public static readonly PhysicsUM Lux = Lumen / (Meter * Meter);                                       // lx = lm/m^2 = cd·sr·m^-2
    public static readonly PhysicsUM Becquerel = new PhysicsUM(time: -1);                               // Bq = s^-1
    public static readonly PhysicsUM Gray = Joule / Kilogram;                                             // Gy = J/kg = m^2·s^-2
    public static readonly PhysicsUM Sievert = Joule / Kilogram;                                          // Sv = J/kg = m^2·s^-2

    // Derived SI Units - Other
    public static readonly PhysicsUM Katal = Mole / Second;                                               // kat = mol/s

    // Common non-SI units
    public static readonly PhysicsUM SquareMeter = Meter * Meter;                                         // m^2
    public static readonly PhysicsUM CubicMeter = Meter * Meter * Meter;                                 // m^3
    public static readonly PhysicsUM Liter = new PhysicsUM(length: 3);                                 // L = m^3 (scaled by 10^-3)
    public static readonly PhysicsUM Gram = Kilogram;                                                     // g (scaled by 10^-3)

    // Information units
    public static readonly PhysicsUM Byte = new PhysicsUM(information: 1);                             // B = 8 bits (in practice)

    static PhysicsUM()
    {
        // Register all known units
        RegisterUnit(Dimensionless);

        // Fundamental units
        RegisterUnit(Meter);
        RegisterUnit(Kilogram);
        RegisterUnit(Second);
        RegisterUnit(Ampere);
        RegisterUnit(Kelvin);
        RegisterUnit(Mole);
        RegisterUnit(Candela);
        RegisterUnit(Radian);
        RegisterUnit(Steradian);
        RegisterUnit(Bit);

        // Mechanical
        RegisterUnit(Hertz);
        RegisterUnit(MeterPerSecond);
        RegisterUnit(MeterPerSecondSquared);
        RegisterUnit(Newton);
        RegisterUnit(Pascal);
        RegisterUnit(Joule);
        RegisterUnit(Watt);

        // Electromagnetic
        RegisterUnit(Coulomb);
        RegisterUnit(Volt);
        RegisterUnit(Farad);
        RegisterUnit(Ohm);
        RegisterUnit(Siemens);
        RegisterUnit(Weber);
        RegisterUnit(Tesla);
        RegisterUnit(Henry);

        // Light and Radiation
        RegisterUnit(Lumen);
        RegisterUnit(Lux);
        RegisterUnit(Becquerel);
        RegisterUnit(Gray);
        RegisterUnit(Sievert);

        // Other
        RegisterUnit(Katal);
        RegisterUnit(SquareMeter);
        RegisterUnit(CubicMeter);
        RegisterUnit(Liter);
        RegisterUnit(Gram);
        RegisterUnit(Byte);
    }

    private static void RegisterUnit(PhysicsUM unit)
    {
        if (!KnownUnits.ContainsKey(unit))
        {
            KnownUnits[unit] = unit;
        }
    }

    /// <summary>
    /// Tries to find an existing known unit that matches the given dimensions.
    /// If found, returns the known unit; otherwise returns the input unit.
    /// </summary>
    private static PhysicsUM GetOrCreateUnit(PhysicsUM unit)
    {
        if (KnownUnits.TryGetValue(unit, out var knownUnit))
        {
            return knownUnit;
        }
        return unit;
    }

    // Multiplication operator: combines units by adding powers
    public static PhysicsUM operator *(PhysicsUM left, PhysicsUM right)
    {
        return GetOrCreateUnit(new PhysicsUM(
            length: left.Length + right.Length,
            mass: left.Mass + right.Mass,
            time: left.Time + right.Time,
            current: left.Current + right.Current,
            temperature: left.Temperature + right.Temperature,
            amount: left.Amount + right.Amount,
            luminosity: left.Luminosity + right.Luminosity,
            angle: left.Angle + right.Angle,
            solidAngle: left.SolidAngle + right.SolidAngle,
            information: left.Information + right.Information
        ));
    }

    // Division operator: combines units by subtracting powers
    public static PhysicsUM operator /(PhysicsUM left, PhysicsUM right)
    {
        return GetOrCreateUnit(new PhysicsUM(
            length: left.Length - right.Length,
            mass: left.Mass - right.Mass,
            time: left.Time - right.Time,
            current: left.Current - right.Current,
            temperature: left.Temperature - right.Temperature,
            amount: left.Amount - right.Amount,
            luminosity: left.Luminosity - right.Luminosity,
            angle: left.Angle - right.Angle,
            solidAngle: left.SolidAngle - right.SolidAngle,
            information: left.Information - right.Information
        ));
    }

    // Addition operator: only valid for identical units
    // Note: In physics, you can only add quantities with the same dimensions
    public static PhysicsUM operator +(PhysicsUM left, PhysicsUM right)
    {
        if (left != right)
        {
            throw new InvalidOperationException(
                $"Cannot add incompatible units: {left.ToName()} and {right.ToName()}. " +
                "Addition is only valid for identical units of measure.");
        }
        return left; // Units don't change when adding same dimensions
    }

    // Subtraction operator: only valid for identical units
    // Note: In physics, you can only subtract quantities with the same dimensions
    public static PhysicsUM operator -(PhysicsUM left, PhysicsUM right)
    {
        if (left != right)
        {
            throw new InvalidOperationException(
                $"Cannot subtract incompatible units: {left.ToName()} and {right.ToName()}. " +
                "Subtraction is only valid for identical units of measure.");
        }
        return left; // Units don't change when subtracting same dimensions
    }

    // Power operator: raises unit to a power
    public static PhysicsUM operator ^(PhysicsUM unit, int power)
    {
        return new PhysicsUM(
            length: unit.Length * power,
            mass: unit.Mass * power,
            time: unit.Time * power,
            current: unit.Current * power,
            temperature: unit.Temperature * power,
            amount: unit.Amount * power,
            luminosity: unit.Luminosity * power,
            angle: unit.Angle * power,
            solidAngle: unit.SolidAngle * power,
            information: unit.Information * power
        );
    }

    // Equality operators
    public static bool operator ==(PhysicsUM left, PhysicsUM right) => left.Equals(right);
    public static bool operator !=(PhysicsUM left, PhysicsUM right) => !left.Equals(right);

    public bool Equals(PhysicsUM other)
    {
        return Length == other.Length &&
               Mass == other.Mass &&
               Time == other.Time &&
               Current == other.Current &&
               Temperature == other.Temperature &&
               Amount == other.Amount &&
               Luminosity == other.Luminosity &&
               Angle == other.Angle &&
               SolidAngle == other.SolidAngle &&
               Information == other.Information;
    }

    public override bool Equals(object? obj) => obj is PhysicsUM other && Equals(other);

    public override int GetHashCode()
    {
        HashCode hash = new HashCode();
        hash.Add(Length);
        hash.Add(Mass);
        hash.Add(Time);
        hash.Add(Current);
        hash.Add(Temperature);
        hash.Add(Amount);
        hash.Add(Luminosity);
        hash.Add(Angle);
        hash.Add(SolidAngle);
        hash.Add(Information);
        return hash.ToHashCode();
    }

    /// <summary>
    /// Returns the symbol representation of this unit of measure.
    /// Example: kg·m^2·s^-2 for Joule
    /// </summary>
    public override string ToString()
    {
        if (this == Dimensionless)
            return "1";

        var parts = new List<string>();

        AddUnitPart(parts, "m", Length);
        AddUnitPart(parts, "kg", Mass);
        AddUnitPart(parts, "s", Time);
        AddUnitPart(parts, "A", Current);
        AddUnitPart(parts, "K", Temperature);
        AddUnitPart(parts, "mol", Amount);
        AddUnitPart(parts, "cd", Luminosity);
        AddUnitPart(parts, "rad", Angle);
        AddUnitPart(parts, "sr", SolidAngle);
        AddUnitPart(parts, "bit", Information);

        return parts.Count > 0 ? string.Join("·", parts) : "1";
    }

    /// <summary>
    /// Returns a readable name for well-known units, or the symbol otherwise.
    /// </summary>
    public string ToName()
    {
        // Check for well-known derived units
        if (this == Newton) return "Newton (N)";
        if (this == Pascal) return "Pascal (Pa)";
        if (this == Joule) return "Joule (J)";
        if (this == Watt) return "Watt (W)";
        if (this == Coulomb) return "Coulomb (C)";
        if (this == Volt) return "Volt (V)";
        if (this == Farad) return "Farad (F)";
        if (this == Ohm) return "Ohm (Ω)";
        if (this == Siemens) return "Siemens (S)";
        if (this == Weber) return "Weber (Wb)";
        if (this == Tesla) return "Tesla (T)";
        if (this == Henry) return "Henry (H)";
        if (this == Lumen) return "Lumen (lm)";
        if (this == Lux) return "Lux (lx)";
        if (this == Hertz) return "Hertz (Hz)";
        if (this == Becquerel) return "Becquerel (Bq)";
        if (this == Gray) return "Gray (Gy)";
        if (this == Sievert) return "Sievert (Sv)";
        if (this == Katal) return "Katal (kat)";

        // Check for fundamental units
        if (this == Meter) return "Meter (m)";
        if (this == Kilogram) return "Kilogram (kg)";
        if (this == Second) return "Second (s)";
        if (this == Ampere) return "Ampere (A)";
        if (this == Kelvin) return "Kelvin (K)";
        if (this == Mole) return "Mole (mol)";
        if (this == Candela) return "Candela (cd)";
        if (this == Radian) return "Radian (rad)";
        if (this == Steradian) return "Steradian (sr)";
        if (this == Bit) return "Bit (bit)";

        // Otherwise return the symbol
        return ToString();
    }

    private static void AddUnitPart(List<string> parts, string symbol, int power)
    {
        if (power == 0)
            return;

        if (power == 1)
        {
            parts.Add(symbol);
        }
        else if (power == -1)
        {
            parts.Add($"{symbol}^-1");
        }
        else if (power > 0)
        {
            parts.Add($"{symbol}^{power}");
        }
        else
        {
            parts.Add($"{symbol}^{power}");
        }
    }

    /// <summary>
    /// Checks if this unit is dimensionless (all powers are zero).
    /// </summary>
    public bool IsDimensionless => this == Dimensionless;

    /// <summary>
    /// Checks if this unit is a fundamental SI unit (exactly one power is 1, others are 0).
    /// </summary>
    public bool IsFundamental
    {
        get
        {
            int nonZeroCount = 0;
            if (Length != 0) nonZeroCount++;
            if (Mass != 0) nonZeroCount++;
            if (Time != 0) nonZeroCount++;
            if (Current != 0) nonZeroCount++;
            if (Temperature != 0) nonZeroCount++;
            if (Amount != 0) nonZeroCount++;
            if (Luminosity != 0) nonZeroCount++;
            if (Angle != 0) nonZeroCount++;
            if (SolidAngle != 0) nonZeroCount++;
            if (Information != 0) nonZeroCount++;

            if (nonZeroCount != 1)
                return false;

            return Math.Abs(Length + Mass + Time + Current + Temperature + 
                          Amount + Luminosity + Angle + SolidAngle + Information) == 1;
        }
    }
}
