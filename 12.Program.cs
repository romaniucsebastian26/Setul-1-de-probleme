// rezolvare exercitiu nr 12 : Determinati cate numere integi divizibile cu n se afla in intervalul [a, b]. 

using System;

class Program
{
    static void Main()
    {
        Console.Write("Introduce-ti a: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Introduce-ti b: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Introduce-ti n: ");
        int n = int.Parse (Console.ReadLine());

        if (n == 0)
        {
            Console.WriteLine("n nu poate fi 0.");
            return;
        }
        int contor = 0;
        for (int i = a; i < b; i++)
        {
            if (i % n == 0)
            {
                contor++;
            }
        }
        Console.WriteLine($"sunt {contor} numere divizibile cu {n}");
    }
}