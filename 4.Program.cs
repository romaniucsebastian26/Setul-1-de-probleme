//Exercitiu cu nr 4 : Detreminati daca un an y este an bisect.
using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti anul y = ");
        int  y = int.Parse(Console.ReadLine());

        if ((y % 4 == 0 && y % 100 != 0) || (y % 400 == 0))
        {
            Console.WriteLine($"Anul {y} este un an bisect.");
        }
        else
        {
            Console.WriteLine($"Anul {y} nu este un an bisect.");
        }
    }
}