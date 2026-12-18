// rezolvare exercitiu nr 15 :Se dau 3 numere. Sa se afiseze in ordine crescatoare. 

using System;
using System.Data;


class Program
{
    static void Main()
    {
        //Citirea celor 3 numere de la tastaura
        Console.Write("a = ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("b = ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("c = ");
        int c = int.Parse(Console.ReadLine());

        int aux;

        if (a > b)
        {
            aux = a;
            a = b;
            b = aux;
        }
        if (a > c)
        {
            aux = a;
            a = c;
            c = aux;

        }
        if (b > c)
        {
            aux = b;
            b = c;
            c = aux;
        }
        // Afisarea in ordine crescatoare
        Console.WriteLine($"Numerele in ordine crescatoare sunt: {a} {b} {c}");
    }
}