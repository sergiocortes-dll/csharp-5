using System;
using csharp_5.Tools;

namespace csharp_5;

class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("¿Que quieres hacer?");
            Console.WriteLine("1. ProductsList");
            Console.WriteLine("2. ShopManager");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    ProductsList.Run();
                    break;
                case "2":
                    ShopManager.Run();
                    break;
                default:
                    continue;
            }
        }
    }
}