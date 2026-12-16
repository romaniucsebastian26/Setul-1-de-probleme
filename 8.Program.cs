// Rezolvare exerciu 8 : (Swap restrictionat) Se dau doua variabile numerice a si b ale carori valori sunt date de intrare. Se cere sa se inverseze
// valorile lor fara a folosi alte variabile suplimentare

using System;

class Program
{
    static void Main()
    { 
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());

        a = a + b;
        b = a - b;
        a = a - b;


        Console.WriteLine($"{a} {b}");
    }
}