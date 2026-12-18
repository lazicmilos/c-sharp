using ispravka_kontrolni3;
using System;
using System.IO;
namespace ispravka_kontrolni3
{
    class BankovniRacun
    {
        private double stanje;
        public double Stanje
        {
            get { return stanje; }
            set
            {
                if (value >= 0)
                {
                    stanje = value;
                }
                else
                {
                    Console.Write("Stanje ne moze biti manje od 0");
                }
            }
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
        BankovniRacun racun = new BankovniRacun();
        Console.WriteLine("Stanje racuna je: "+racun.Stanje);
        }
    }
}
