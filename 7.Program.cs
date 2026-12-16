// Rezolvare exercitiu 7 :(Swap) Se dau doua variabile numerice a si b ale carori valori sunt date de intrare.
// Se cere sa se inverseze valorile lor. 

using System;

class Program
{
    static void Main()
    { 
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        // Inversarea valorilor 
        (a, b) = (b, a);

        Console.WriteLine($"{a} {b}");
    }
}
