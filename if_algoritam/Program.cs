namespace if_algoritam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int zlato = 9;
            int srebro = 7;
            int broj = 3;
            if (broj > zlato)
            {
                srebro = zlato;
                zlato = broj;
            }
            else if (broj > srebro)
            {
                srebro = broj;
            }
            Console.WriteLine($"zlato {zlato}, srebro {srebro}");
        }
    }
}
