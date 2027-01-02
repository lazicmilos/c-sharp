using System.ComponentModel;

namespace dva_broja
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 3; //sok
            int b = 8; //mleko
            int c; //prazna casa
            c = a;
            a=b;
            b = c;
            
            Console.WriteLine($"{a} {b}");
        }
    }
}
