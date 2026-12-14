// Exercitiu cu nr 5 : Extrageti si afisati a k-a cifra de la sfarsitul unui numar. Cifrele se numara de la dreapta la stanga

using System;

class Program
{ 
    static void Main()
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        Console.Write("k = ");
        int k = int.Parse(Console.ReadLine());

        int copie = Math.Abs(n);
        if (k < 0)
        {
            Console.WriteLine("Pozitia k trebuie sa fie cel putin 1.");
            return;
        }
        //Eliminam ultimele k - 1 cifre
        for (int i = 1; i < k; i++)
        {
            copie = copie / 10;
        }
        //Daca copie a ajuns 0 (cu exceptia cazului in care n chiar era 0 si k == 1),
        // inseamnan ca numarul are mai putine de k cifre
        if (copie == 0 && !(n == 0 && k == 1))
        {
            Console.WriteLine($"Numarul {n} are mai putine de {k} cifre");
        }
        else
        {
            int cifra = copie % 10;
            Console.WriteLine($"cifra de la dreapta la stanga a lui {n} este: {cifra}");
        }
    }
}

