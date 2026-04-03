using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// This comment was added on the feature-branch

namespace Activity2SimpleConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isCorrectGuess = false;
            Random random = new Random();

            string[] t1Players = { "Faker", "Peyz", "Doran", "Keria", "Oner" };

            int randomIndex = random.Next(t1Players.Length);
            string targerPlayer = t1Players[randomIndex];

            Console.WriteLine("           GUESS WHO IS THAT T1 PLAYER!!");
            Console.WriteLine("- - - - - - - - - - - - - - - - - - - - - - - - - - - ");
            Console.WriteLine("Hint:(Its either Doran, Oner, Faker, Peyz or Keria)");
            Console.WriteLine("If you guess the name correctly, you are the GOAT!");

            while (!isCorrectGuess)
            {
                Console.WriteLine("\n-----------------------------------------------------");
                Console.Write("Enter your guess: ");
                string userGuess = Console.ReadLine();

                if (string.Equals(userGuess, targerPlayer, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("You are the GOAT! The player is indeed " + targerPlayer + "!");
                    isCorrectGuess = true;
                }
                else
                {
                    Console.WriteLine("Ooops Wrong Player!");
                }
            }

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();
        }
    }
}
