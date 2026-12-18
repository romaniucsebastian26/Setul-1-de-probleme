// Rezolvarea exercitiului cu nr 13:Determianti cati ani bisecti sunt intre anii y1 si y2.

using System;
using System.Reflection.Metadata.Ecma335;


class Program
{
    static long AniBisectiPanaLa(long y)
    {
        if (y < 0) return 0;
        return (y / 4) - (y / 100) + (y / 400);
    }
    static void Main()
    {
       Console.Write("Introduce-ti primul an (y1): ");
        long y1 = long.Parse(Console.ReadLine());

        Console.Write("Introduce-ti al doilea an (y2): ");
        long y2 = long.Parse(Console.ReadLine());

        // Ne asiguram ca y1 < y2
        if (y1 > y2)
        {
            long temp = y1;
            y1 = y2;
            y2 = temp;
        }
        long numarAniBisecti = AniBisectiPanaLa(y2) - AniBisectiPanaLa(y1 - 1);

        Console.WriteLine($"Intre ani {y1} si {y2} (inclusiv) sunt {numarAniBisecti} ani bisecti.");
    }
}