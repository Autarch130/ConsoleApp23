using System;
using System.Collections.Generic;

public struct Vector2D
{
    public double X { get; }
    public double Y { get; }

    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public static Vector2D operator +(Vector2D a, Vector2D b)
    {
        return new Vector2D(a.X + b.X, a.Y + b.Y);
    }

    public static Vector2D operator -(Vector2D a, Vector2D b)
    {
        return new Vector2D(a.X - b.X, a.Y - b.Y);
    }

    public static Vector2D operator *(Vector2D v, double scalar)
    {
        return new Vector2D(v.X * scalar, v.Y * scalar);
    }

    public static Vector2D operator *(double scalar, Vector2D v)
    {
        return new Vector2D(v.X * scalar, v.Y * scalar);
    }

    public override string ToString()
    {
        return $"({X}; {Y})";
    }
}

public class Fraction : IComparable<Fraction>
{
    public int Numerator { get; private set; }
    public int Denominator { get; private set; }

    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
            throw new ArgumentException("Знаменатель не может быть равен 0");

        Numerator = numerator;
        Denominator = denominator;
        Simplify();
    }

    private void Simplify()
    {
        int gcd = GCD(Math.Abs(Numerator), Math.Abs(Denominator));
        Numerator /= gcd;
        Denominator /= gcd;

        if (Denominator < 0)
        {
            Numerator = -Numerator;
            Denominator = -Denominator;
        }
    }

    private static int GCD(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    public static Fraction operator +(Fraction a, Fraction b)
    {
        int newNumerator = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
        int newDenominator = a.Denominator * b.Denominator;
        return new Fraction(newNumerator, newDenominator);
    }

    public static Fraction operator -(Fraction a, Fraction b)
    {
        int newNumerator = a.Numerator * b.Denominator - b.Numerator * a.Denominator;
        int newDenominator = a.Denominator * b.Denominator;
        return new Fraction(newNumerator, newDenominator);
    }

    public static Fraction operator *(Fraction a, Fraction b)
    {
        return new Fraction(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
    }

    public static Fraction operator /(Fraction a, Fraction b)
    {
        if (b.Numerator == 0)
            throw new DivideByZeroException("Деление на ноль");
        return new Fraction(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
    }
    public static bool operator ==(Fraction a, Fraction b)
    {
        if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.Numerator == b.Numerator && a.Denominator == b.Denominator;
    }

    public static bool operator !=(Fraction a, Fraction b) => !(a == b);

    public static bool operator <(Fraction a, Fraction b) => a.CompareTo(b) < 0;
    public static bool operator >(Fraction a, Fraction b) => a.CompareTo(b) > 0;
    public static bool operator <=(Fraction a, Fraction b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Fraction a, Fraction b) => a.CompareTo(b) >= 0;

    public int CompareTo(Fraction other)
    {
        if (other == null) return 1;
        long left = (long)Numerator * other.Denominator;
        long right = (long)other.Numerator * Denominator;
        return left.CompareTo(right);
    }

    public override bool Equals(object obj)
    {
        return obj is Fraction other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }
}
public class Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
    }

    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new ArgumentException($"Нельзя складывать валюты: {a.Currency} и {b.Currency}");
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money operator -(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new ArgumentException($"Нельзя вычитать валюты: {a.Currency} и {b.Currency}");
        return new Money(a.Amount - b.Amount, a.Currency);
    }

    public static Money operator *(Money m, decimal multiplier)
    {
        return new Money(m.Amount * multiplier, m.Currency);
    }

    public static Money operator *(decimal multiplier, Money m)
    {
        return new Money(m.Amount * multiplier, m.Currency);
    }

    public static bool operator ==(Money a, Money b)
    {
        if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
        if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
        return a.Amount == b.Amount && a.Currency == b.Currency;
    }

    public static bool operator !=(Money a, Money b) => !(a == b);

    public override bool Equals(object obj)
    {
        return obj is Money other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }

    public override string ToString()
    {
        return $"{Amount:F2} {Currency}";
    }
}
public class Matrix2x2
{
    public double A { get; }
    public double B { get; }
    public double C { get; }
    public double D { get; }

    public Matrix2x2(double a, double b, double c, double d)
    {
        A = a; B = b; C = c; D = d;
    }

    public static Matrix2x2 operator -(Matrix2x2 m)
    {
        return new Matrix2x2(-m.A, -m.B, -m.C, -m.D);
    }

    public static Matrix2x2 operator +(Matrix2x2 m1, Matrix2x2 m2)
    {
        return new Matrix2x2(m1.A + m2.A, m1.B + m2.B, m1.C + m2.C, m1.D + m2.D);
    }

    public static Matrix2x2 operator *(Matrix2x2 m1, Matrix2x2 m2)
    {
        return new Matrix2x2(
            m1.A * m2.A + m1.B * m2.C, 
            m1.A * m2.B + m1.B * m2.D, 
            m1.C * m2.A + m1.D * m2.C, 
            m1.C * m2.B + m1.D * m2.D 
        );
    }

    public override string ToString()
    {
        return $"[{A:F1}, {B:F1}; {C:F1}, {D:F1}]";
    }
}

public struct Complex
{
    public double Real { get; }
    public double Imaginary { get; }

    public Complex(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public static Complex operator +(Complex a, Complex b)
    {
        return new Complex(a.Real + b.Real, a.Imaginary + b.Imaginary);
    }

    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex(a.Real - b.Real, a.Imaginary - b.Imaginary);
    }

    public static Complex operator *(Complex a, Complex b)
    {
        return new Complex(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real
        );
    }

    public override string ToString()
    {
        string sign = Imaginary >= 0 ? "+" : "";
        return $"{Real} {sign}{Imaginary}i";
    }
}


class Program
{
    static void Main()
    {

        Console.WriteLine("===== 1. Vector2D =====");
        var v1 = new Vector2D(3, 4);
        var v2 = new Vector2D(1, 2);
        Console.WriteLine($"v1 = {v1}");
        Console.WriteLine($"v2 = {v2}");
        Console.WriteLine($"v1 + v2 = {v1 + v2}");
        Console.WriteLine($"v1 - v2 = {v1 - v2}");
        Console.WriteLine($"v1 * 2 = {v1 * 2}");
        Console.WriteLine($"3 * v1 = {3 * v1}\n");

        Console.WriteLine("===== 2. Fraction =====");
        var f1 = new Fraction(1, 2);
        var f2 = new Fraction(1, 3);
        Console.WriteLine($"f1 = {f1}");
        Console.WriteLine($"f2 = {f2}");
        Console.WriteLine($"f1 + f2 = {f1 + f2}");
        Console.WriteLine($"f1 - f2 = {f1 - f2}");
        Console.WriteLine($"f1 * f2 = {f1 * f2}");
        Console.WriteLine($"f1 / f2 = {f1 / f2}");
        Console.WriteLine($"f1 == f2: {f1 == f2}");
        Console.WriteLine($"f1 != f2: {f1 != f2}");
        Console.WriteLine($"f1 < f2: {f1 < f2}");
        Console.WriteLine($"f1 > f2: {f1 > f2}\n");

        Console.WriteLine("===== 3. Money =====");
        var m1 = new Money(100.50m, "USD");
        var m2 = new Money(50.25m, "USD");
        var m3 = new Money(200m, "EUR");
        Console.WriteLine($"m1 = {m1}");
        Console.WriteLine($"m2 = {m2}");
        Console.WriteLine($"m1 + m2 = {m1 + m2}");
        Console.WriteLine($"m1 - m2 = {m1 - m2}");
        Console.WriteLine($"m1 * 1.2m = {m1 * 1.2m}");
        Console.WriteLine($"m1 == m2: {m1 == m2}");
        Console.WriteLine($"m1 != m2: {m1 != m2}");

        try
        {
            Console.WriteLine($"Попытка сложить валюты: {m1 + m3}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        Console.WriteLine();

        Console.WriteLine("===== 4. Matrix2x2 =====");
        var mat1 = new Matrix2x2(1, 2, 3, 4);
        var mat2 = new Matrix2x2(5, 6, 7, 8);
        Console.WriteLine($"mat1 = {mat1}");
        Console.WriteLine($"mat2 = {mat2}");
        Console.WriteLine($"-mat1 = {-mat1}");
        Console.WriteLine($"mat1 + mat2 = {mat1 + mat2}");
        Console.WriteLine($"mat1 * mat2 = {mat1 * mat2}\n");

        Console.WriteLine("===== 5. Complex =====");
        var c1 = new Complex(3, 2);
        var c2 = new Complex(1, 4);
        Console.WriteLine($"c1 = {c1}");
        Console.WriteLine($"c2 = {c2}");
        Console.WriteLine($"c1 + c2 = {c1 + c2}");
        Console.WriteLine($"c1 - c2 = {c1 - c2}");
        Console.WriteLine($"c1 * c2 = {c1 * c2}");

        Console.WriteLine($"Ожидаемый результат: -5 + 14i");
    }
}