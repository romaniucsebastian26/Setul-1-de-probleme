//Exercitiu cu nr 1 : Rezolvati ecuatia de gradul 1 cu o necunoscuta: ax+b = 0, unde a si b sunt date de intrare. 
using System;

class Program
{
    static void Main()
    {
        // Citim datele de intrare (folosim tipul double pentru numerele reale)
        Console.Write("a = ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("b = ");
        double b = double.Parse(Console.ReadLine());

        // Analizam cazurile
        if (a != 0)
        {
            double x = -b / a;
            // evitam afisarea lui "-0" in cazul in care b este 0
            if (x == 0) x = 0;
            Console.WriteLine($"Solutia ecuatiei este: x = {x}");
        }
        else // a == 0
        {
            if (b == 0)
            {
                Console.WriteLine("Ecuatia are o infinitate de solutii.");
            }
            else
            {
                Console.WriteLine("Ecuatia nu are solutii (imposibila)"); 
            }
        }
    }
}
