using System;

class Program
{
    static void Main()
    {
        Console.Write("a = ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("b = ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("c = ");
        double c = double.Parse(Console.ReadLine());

        if (a > 0 && b > 0 && c > 0 && (a + b > c) && (a + c > b) && (b + c > a))
        {
            Console.WriteLine($"Numerele {a}, {b} si {c} POT fi lungimile laturilor unui triunghi.");
        }
        else
        {
            Console.WriteLine($"Numerele {a}, {b} si {c} NU pot fi lungimile laturilor unui triunghi.");
        }
    }
}