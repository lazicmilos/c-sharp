namespace ispravka_kontorlni1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Unesite broj n: ");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Unesite broj x ");
            int x = int.Parse(Console.ReadLine());
            Console.Write("Unesite broj y ");
            int y = int.Parse(Console.ReadLine());
            if (x == 0 || y == 0)
            {
                Console.WriteLine("Uneli ste nulu");
                return;
            }
            for(int i = 0; i <= n; i++)
            {
                if(i%x==0 && i % y == 0)
                {
                    Console.WriteLine(i);
                }
            }

        }
    }
}
