// Exercitiu cu nr 2 : Rezolvati ecuatia de gradul 2 cu o necunoscuta: ax^2 + bx + c = 0, unde a, b si c sunt date de intrare. Tratati toate cazurile posibile. 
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

        if (a == 0)
        {
            if (b != 0)
            {
                double x = -c / b;
                if (x == 0) x = 0;
                Console.WriteLine($"Ecuatie de gradul 1. Solutia: x = {x}");
            }
            else
            {
                if (c == 0)
                    Console.WriteLine("Ecuatia are o infinitate de solutii.");
                else
                    Console.WriteLine("Ecuatia nu are solutii.");
            }
        }
        else // a != 0 (ecuatie de gradul 2)
        {
            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b + Math.Sqrt(delta)) / (2 * a);
                if (x1 == 0) x1 = 0;
                if (x2 == 0) x2 = 0;
                Console.WriteLine($"Doua solutii reale distincte: x1 = {x1}, x2 = {x2}");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                if (x == 0) x = 0;
                Console.WriteLine($"O solutie reala dubla: x1 = x2 = {x}");
            }
            else // delta < 0
            {
                double parteReala = -b / (2 * a);
                double parteImaginara = Math.Sqrt(-delta) / (2 * a);
                if (parteReala == 0) parteReala = 0;
                Console.WriteLine("Nu exista solutii reale.");
                Console.WriteLine($"Solutii complexe: x1 = {parteReala} - {parteImaginara}i, x2 = {parteReala} + {parteImaginara}i");
            }
        }
    }
}
