// See https://aka.ms/new-console-template for more information

using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;

namespace WordGame {
    class Program
    {
        public static string playerA = "";
        public static string playerB = "";
        public static string aWord;
        public static string bWord;
        public static int aPoint = 0;
        public static int bPoint = 0;
        // public static char[] alphabet;
        public static List<char> alphabet = new List<char>();
        // public static char[] vowels;
        public static List<char> vowels = new List<char>();
        // public static char[] constants;
        public static List<char> constants = new List<char>();
        // public static string[] playedWords;
        public static List<string> playedWords = new List<string>();



        public void PlayerNames()
        {
            Console.WriteLine("Player A:");
            playerA = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(playerA))
            {
                Console.WriteLine("Player A, please enter a valid name:");
                playerA = Console.ReadLine();
            }

            Console.WriteLine("Player B:");
            playerB = Console.ReadLine();

            while (playerA == playerB || string.IsNullOrWhiteSpace(playerB))
            {
                Console.WriteLine("Player B, please choose a different name:");
                playerB = Console.ReadLine();
            }
        }

        public void Game()
        {
            

                Console.WriteLine(playerA + " - A choose your word of play >> ");
                aWord = Console.ReadLine();
                aPoint = aPoint + (aWord?.Length ?? 0);
                Console.WriteLine($"{playerA} has {aPoint} points.");
                playedWords.Add(aWord);
                Console.WriteLine(playedWords);

                Console.WriteLine(playerB + " - B show me the word you see >> ");
                bWord = Console.ReadLine();
                bPoint = bPoint + (bWord?.Length ?? 0);
                Console.WriteLine($"{playerB} has {bPoint} points.");
                playedWords.Add(bWord);
                Console.WriteLine(playedWords);



           

        }


        public static void Main(string[] args)
        {
            //Declaring a new instance of the Program class to access its methods and properties
            var app = new Program();
            //Executes method to get and store player names
            app.PlayerNames();
            
            //do... while loop to execute the main game loop functionality until either player "Gives up"
            do
            {
            app.Game();
             } while(aWord != "Give up" || bWord != "Give up");
             
            // Console.WriteLine("Press any key to exit...");
            // Console.ReadKey();
  
        }
    }
}