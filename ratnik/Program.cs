using System;

class Program
{
    static void Main()
    {
        int ratnik = 30;   // životi ratnika
        int mag = 20;      // životi maga

        while (ratnik > 0 && mag > 0)
        {
            mag = mag - 8;
            if (mag > 0)
            {
                ratnik = ratnik - 10;
            }   
            Console.WriteLine($"Ratnik: {ratnik}, Mag: {mag}");
        }

        Console.WriteLine("Borba je gotova!");
    }
}