using System;
namespace ConsoleApp13
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in ditt lösenord!");
            string password = Console.ReadLine();
            string hemligt = "Hemligt";

            do
            {
                Console.WriteLine("Fel lösenord, försök igen:");
                password = Console.ReadLine();
            }
            while (password != hemligt);
        }
    }
}