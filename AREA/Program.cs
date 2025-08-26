using System;


namespace AREA
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2,  r;

            Console.WriteLine("Ingrese la base  ");

            n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese la altura  ");

            n2 = int.Parse(Console.ReadLine());


            r = (n1 * n2 / 2);

            Console.WriteLine("el area del triangulo es : " + r);
        }
    }
}
