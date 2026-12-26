namespace Klasa_ili_Struktura
{
    class Igrac { public int Poeni; }
    struct Pozicija { public int x; }
    internal class Program
    {
        static void Main(string[] args)
        {
            Igrac i1 = new Igrac();
            i1.Poeni = 10;
            Igrac i2 = i1;
            i2.Poeni = 50; //i1.Poeni je 50 jer klasa dobija referencu do objekta i njegovih promenljivih i zbog i2=i1 upisuje 50 i u i1
            Pozicija p1 = new Pozicija();
            p1.x = 10;
            Pozicija p2 = p1;
            p2.x = 50;
            //p1.x je 10 jer struktura kopira obe promenljive objekta i gleda ih razlicito

        }
    }
}
