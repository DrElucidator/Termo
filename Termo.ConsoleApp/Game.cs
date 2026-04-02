namespace Termo.ConsoleApp;

public static class Game
{
    public static int SortWord()
    {
        Random Sorted = new();
        int Num = Sorted.Next(0, GetWord(0).Length);
        return Num;
    }

    public static string GetWord(int Num)
    {
        string[] Words = ["TERMO", "MORNO", "MASSA", "MORSA", "CAUSA", "CORSA", "MORRO", "CARRO", "POSSA", "PENSA", "TENTE", "CARTA", "PIANO", "GENTE"];
        return Words[Num];
    }

    public static void RunGame(string SecretWord)
    {
        int MaxAttempts = 5;
        char[] GuessedLetters = new char[SecretWord.Length];

        for (int Try = 1; Try <= MaxAttempts; Try++)
        {
            Console.Clear();
            UI.ShowHeader();

            Console.WriteLine($"\nTentativa {Try} de {MaxAttempts}\n");
            UI.ShowLetters(SecretWord, GuessedLetters);

            Console.WriteLine("\nDigite uma letra ou um palpite para a palavra secreta: ");
            string? Guess = Console.ReadLine()?.ToUpper();
            if (Guess == SecretWord)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine($"\nParabéns! Você adivinhou a palavra secreta: {SecretWord}");
                Console.ResetColor();
                return;
            }
            else if (!string.IsNullOrEmpty(Guess))
            {
                if (Guess.Length > 1)
                {
                    for (int i = 0; i < Guess.Length; i++)
                    {
                        char Letter = Guess[i];
                        if (i < SecretWord.Length && SecretWord[i] == Letter)
                        {
                            Console.ForegroundColor = ConsoleColor.DarkGreen;
                            GuessedLetters[i] = Letter;
                        }
                        else if (SecretWord.Contains(Letter))
                            Console.ForegroundColor = ConsoleColor.DarkYellow;

                        else
                            Console.ForegroundColor = ConsoleColor.DarkRed;

                        Console.Write(Letter + " ");
                        Console.ResetColor();
                    }
                }
                else
                {
                    char Letter = Guess[0];
                    if (SecretWord.Contains(Letter))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGreen;
                        Console.WriteLine("Letra encontrata!");
                        Console.ResetColor();
                        for (int i = 0; i < SecretWord.Length; i++)
                        {
                            if (SecretWord[i] == Letter)
                                GuessedLetters[i] = Letter;
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Letra não encontrada!");
                        Console.ResetColor();
                    }
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida! Por favor, digite uma letra ou um palpite válido.");
                continue;
            }
        }
        if (new string(GuessedLetters) == SecretWord)
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"\nParabéns! Você adivinhou a palavra secreta: {SecretWord}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\nSuas tentativas acabaram! Você não conseguiu adivinhar a palavra secreta.");
            Console.ResetColor();
            Console.WriteLine($"\nA palavra secreta era {SecretWord}\n");
        }
    }
}