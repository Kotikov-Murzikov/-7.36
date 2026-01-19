
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());


        double h = 0;
        double t = 0;


        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ploshad`: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write($"Urozhainost`: ");
            double y = double.Parse(Console.ReadLine());

            h += a;
            t += a * y;
        }
        


        double e = t / h;
        
        Console.WriteLine($"Pshenitsa = {t:F0}, 2 = {e:F1}");
    }
}