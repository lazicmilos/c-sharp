namespace klasa_pas
{
    class Pas {
       public int Dlaka;
        
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Pas reks = new Pas();
            reks.Dlaka = 10;

            Pas zucko = reks;
            Console.WriteLine("Isti pas? " + ReferenceEquals(reks, zucko));

            zucko = new Pas();
            Console.WriteLine("Isti pas? " + ReferenceEquals(reks, zucko));

            zucko.Dlaka = 0;
            Console.WriteLine("Reks: " + reks.Dlaka);
            Console.WriteLine("Zucko: " + zucko.Dlaka);

        }
    }
}
