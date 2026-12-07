namespace AdventOfCode;

public readonly record struct Vect(int X, int Y)
{
    public static Vect operator +(Vect a, Vect b) => new(a.X + b.X, a.Y + b.Y);
    public static Vect operator -(Vect a, Vect b) => new(a.X - b.X, a.Y - b.Y);
    public static Vect operator *(int k, Vect v) => new(k * v.X, k * v.Y);
    public static Vect operator /(Vect v, int k) => new(v.X / k, v.Y / k);

    public override string ToString() => $"{X},{Y}";
}
