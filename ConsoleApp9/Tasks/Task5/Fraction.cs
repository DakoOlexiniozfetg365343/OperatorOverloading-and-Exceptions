namespace ConsoleApp9.Tasks.Task5;

public class Fraction
{
    private int _numerator;
    private int _denominator;
    
    public int Numerator { get; set; }

    public int Denominator
    {
        get => _denominator;
        set
        {
            if(value == 0)
                throw new ArgumentOutOfRangeException(nameof(value), value, "Fraction value must be positive.");
            
            _denominator = value;
        }
    }

    public static Fraction operator +(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var numerator = first.Numerator * second.Denominator + second.Numerator * first.Denominator;
        var denominator = first.Denominator * second.Denominator;
        return new Fraction(numerator, denominator).Reduce();
    }

    public static Fraction operator -(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var numerator = first.Numerator * second.Denominator - second.Numerator * first.Denominator;
        var denominator = first.Denominator * second.Denominator;
        return new Fraction(numerator, denominator).Reduce();
    }
    public static Fraction operator *(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var numerator = first.Numerator * second.Numerator;
        var denominator = first.Denominator * second.Denominator;
        return new Fraction(numerator, denominator).Reduce();
    }
    public static Fraction operator /(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (second.Numerator == 0)
            throw new DivideByZeroException("Cannot divide by zero fraction.");

        var numerator = first.Numerator * second.Denominator;
        var denominator = first.Denominator * second.Numerator;
        return new Fraction(numerator, denominator).Reduce();
    }

    public static bool operator ==(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Equals(second);
    }
    public static bool operator !=(Fraction first, Fraction second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return !(first == second);
    }
    
    public Fraction(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
    }
    
    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }
    
    private Fraction Reduce()
    {
        var gcd = Gcd(Numerator, Denominator);
        return new Fraction(Numerator / gcd, Denominator / gcd);
    }
    
    private static int Gcd(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    public override bool Equals(object obj)
    {
        if(obj is not  Fraction other) return false;
        return Numerator * other.Denominator == Denominator * other.Numerator;
    }

    public override int GetHashCode()
    {
        return (Numerator,Denominator).GetHashCode();
    }
    
    
}