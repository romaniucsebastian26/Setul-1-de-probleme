// rezolvarea exercitiului nr 11 :  Afisati in ordine inversa cifrele unui numar n. 

using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduceti numarul n: ");
        int n = int.Parse(Console.ReadLine());

        // Cazul special cand numarul este 0 
        if (n == 0)
        {
            Console.WriteLine(0);
            return;
        }
        // Tratarea numerelor negative
        if (n < 0)
        {
            Console.Write("-");
            n = -n;
        }
        // Extragem si afisam fiecare cifra de la coada la cap 
        while (n > 0)
        {
            int ultimaCifra = n % 10;
            Console.Write(ultimaCifra + " ");
            n = n / 10;
        }
    }
}