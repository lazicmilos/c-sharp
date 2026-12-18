namespace ispravka_kontrolni2
{
    class Proizvod
    {
        public string naziv;
        public double cena;
        public Proizvod(string naziv, double cena)
        {
            this.naziv = naziv;
            this.cena = cena;
        }
        public void Ispis()
        {
            Console.WriteLine("Naziv proizvoda:" + naziv);
            Console.WriteLine("Cena proizvoda:" + cena);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Proizvod p1 = new Proizvod("Prozor", 5000);
            Proizvod p2 = new Proizvod("Monitor", 6000);
            Proizvod p3 = new Proizvod("Mis", 1200);
            double ukupno = p1.cena + p2.cena + p3.cena;
            p1.Ispis();
            p2.Ispis();
            p3.Ispis();
            Console.WriteLine("Ukupna cena sva tri proizvoda je :" + ukupno);

        }
    }
}
