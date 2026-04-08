namespace Termo.ConsoleApp
{
    public static class UI
    {
        public static void ShowHeader()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Bem vindo ao jogo Termo!\n");
            Console.WriteLine("O objetivo é adivinhar a palavra secreta, letra por letra ou escrevendo um palpite.\n");
            Console.WriteLine("Boa sorte!");
            Console.ResetColor();
        }

        public static void ShowLetter(string SecretWord)
        {
            string NotFound = string.Join(" ", new string('_', SecretWord.Length));
            Console.Write($"\n{NotFound}\n");
        }

        public static void ShowLetters(string SecretWord, char[] GuessedLetters)
        {
            for (int i = 0; i < SecretWord.Length; i++)
            {
                if (GuessedLetters[i] != '\0')
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(GuessedLetters[i] + " ");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.Write("_ ");
                }
                Console.ResetColor();
            }
            Console.WriteLine();
        }

        public static void ShowPreviousGuesses(System.Collections.Generic.List<string> guesses, string SecretWord)
        {
            if (guesses == null || guesses.Count == 0)
                return;

            Console.WriteLine("Tentativas anteriores:");
            for (int i = 0; i < guesses.Count; i++)
            {
                Console.Write($"{i + 1}. ");
                string guess = guesses[i];
                for (int j = 0; j < guess.Length; j++)
                {
                    char letter = guess[j];
                    if (j < SecretWord.Length && SecretWord[j] == letter)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                    }
                    else if (SecretWord.Contains(letter))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                    }
                    Console.Write(letter);
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public static void ShowVictoryMSG(string SecretWord)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\nParabéns! Você adivinhou a palavra secreta: {SecretWord}");
            Console.ResetColor();
            return;
        }
    }
}