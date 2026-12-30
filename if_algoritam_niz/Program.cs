namespace if_algoritam_niz
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int[] niz = { -2, -9 };
            int? srebro = null;
            int zlato = niz[0];
            for (int i = 0; i < niz.Length; i++)
            {
                if (niz[i] > zlato)
                {
                    srebro = zlato;
                    zlato = niz[i];
                }
                else if (niz[i] < zlato && (srebro == null || niz[i]>srebro))
                {
                    srebro = niz[i];
                }
               
            }
            Console.WriteLine($"zlato {zlato}, srebro {srebro}");
        }
    }
}
