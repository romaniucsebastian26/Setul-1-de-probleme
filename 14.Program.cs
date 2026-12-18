// Rezolvare Exercitiu 14:Determianti daca un numar n este palindrom. (un numar este palindrom daca citit invers obtinem un numar egal cu el,
// de ex. 121 sau 12321. 

using System;


class Program
{
    static void Main()
    {
        Console.Write("Introduce-ti numarul n = ");
        int n = int.Parse(Console.ReadLine());

        int copie = n;     // Pastram valoarea initiala a lui n 
        int oglindit = 0; // Aici vom construi numarul invers

        while (copie > 0)
        {
            int ultimaCifra = copie % 10;           // Extragem ultima cifra
            oglindit = oglindit * 10 + ultimaCifra; // O adaugam la oglindit
            copie = copie / 10;                     // Eleminam ultima cifra din copie
        }
        if (n == oglindit)
        {
            Console.WriteLine($"Numarul {n} este palindrom.");
        }
        else
        {
            Console.WriteLine($"Numarul {n} nu este palindrom.");
        }
    }
}