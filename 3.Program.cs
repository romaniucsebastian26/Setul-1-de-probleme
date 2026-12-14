// Exercitiu cu nr 3 : Determinati daca n se divide cu k, unde n si k sunt date de intrare.
using System;

class Program
{
    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("k = ");
        int k = int.Parse(Console.ReadLine());

        if (k == 0)
        {
            Console.WriteLine("Impartirea la 0 nu este posibila.");
        }
        else if (n % k == 0)
        {
            Console.WriteLine($"{n} se divide cu {k}.");
        }
        else
        {
            Console.WriteLine($"{n} nu se divide cu {k}. ");
        }
    }
}