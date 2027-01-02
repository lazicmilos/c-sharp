namespace Druga_Najamanja_static
{
    internal class Program
    {
        public static int? DrugaNajmanja(int[] niz)
        {
            // 4 9 7
            //dolazi broj 4 njega cuvamo
            //dolazi broj 9 njega poredimo sa prvim brojem i stavljamo na prvo mesto ako je veci, 4 ide na drugo mesto
            //dolazi 7 koji poredimo sa oba i stavljamo na drugo mesto i ispisujemo
            int prvi = niz[0];
            int? drugi = null;
            for (int i = 0; i < niz.Length; i++)
            {
                if (niz[i] < prvi)
                {
                    drugi = prvi;
                    prvi = niz[i];
                }
                else if (niz[i] > prvi && (drugi == null || niz[i] < drugi))
                {
                    drugi = niz[i];
                }

            }
            return drugi;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(DrugaNajmanja(new int[] { 4, 9, 7 }));    // 7
            Console.WriteLine(DrugaNajmanja(new int[] { 5, 5, 3 }));    // 5
            Console.WriteLine(DrugaNajmanja(new int[] { -2, -9 }));     // -2
            Console.WriteLine(DrugaNajmanja(new int[] { 4, 4, 4 }));    // prazno
        }
    }
}
