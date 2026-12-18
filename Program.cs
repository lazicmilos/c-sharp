using System.Security.Cryptography.X509Certificates;

namespace isrpavka_kontrolni4
{
    class Student
    {
        public string ime;
        public static int brojStudenata = 0;
        public Student(string ime)
        {
            this.ime = ime;
            brojStudenata++;
        }
    }
  
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student("Marko");
            Student s2 = new Student("Milos");
            Student s3 = new Student("Zarko");
            Console.WriteLine("Ukupno ima :" +Student.brojStudenata);
        }
    }
}
