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
    }
}