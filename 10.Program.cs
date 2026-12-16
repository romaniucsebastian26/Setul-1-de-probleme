// Rezolvare exericitiu cu nr 10:Test de primalitate: determinati daca un numar n este prim.

using System;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        bool estePrim = true;

        if (n < 2)
        {
            estePrim = false;
        }
        else
        {
            for (int i = 2; i * i < n; i++)
            {
                if (n % i == 0)
                { 
                    estePrim = false;
                    break;
                }
            }
        }
        if (estePrim)
        {
            Console.WriteLine("DA");
        }
        else
        {
            Console.WriteLine("NU");
        }
    }
}