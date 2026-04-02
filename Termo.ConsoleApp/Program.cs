using System.Formats.Asn1;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        ShowHeader();
        do
        {
            int SortedWord = SortWord();
            string SecretWord = GetWord(SortedWord);
            ShowLetter(SecretWord);
            RunGame(SecretWord);
        } while (Retry());
    }
    static void ShowHeader()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Bem vindo ao jogo Termo!\n");
        Console.WriteLine("O objetivo é adivinhar a palavra secreta, letra por letra ou escrevendo um palpite.\n");
        Console.WriteLine("Boa sorte!");
        Console.ResetColor();
    }
    static void ShowLetter(string SecretWord)
    {
        string NotFound = string.Join(" ", new string('_', SecretWord.Length));
        Console.Write($"\n{NotFound}\n");
    }
    static int SortWord()
    {
        Random Sorted = new();
        int Num = Sorted.Next(0, 5);
        return Num;
    }
    static string GetWord(int Num)
    {
        string[] Words = ["TERMO", "MORNO", "MASSA", "MORSA", "CAUSA", "CORSA", "MORRO", "CARRO", "POSSA", "PENSA", "TENTE", "CARTA", "PIANO", "GENTE"];
        return Words[Num];
    }
    static void RunGame(string SecretWord)
    {
        int MaxAttempts = 5;
        char[] GuessedLetters = new char[SecretWord.Length];

        for (int Try = 1; Try <= MaxAttempts; Try++)
        {
            Console.Clear();
            ShowHeader();

            Console.WriteLine($"\nTentativa {Try} de {MaxAttempts}\n");
            ShowLetters(SecretWord, GuessedLetters);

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
                        {
                            Console.ForegroundColor = ConsoleColor.DarkYellow;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                        }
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
            System.Console.WriteLine("\nSuas tentativas acabaram! Você não conseguiu adivinhar a palavra secreta.");
            Console.ResetColor();
            Console.WriteLine($"\nA palavra secreta era {SecretWord}\n");
        }
    }
    static void ShowLetters(string SecretWord, char[] GuessedLetters)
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
    static bool Retry()
    {
        Console.WriteLine("Deseja jogar novamente? [s/n]: ");
        char RePlayGame = Console.ReadKey().KeyChar;
        if (char.ToLower(RePlayGame) == 's')
            return true;
        else if (char.ToLower(RePlayGame) == 'n')
        {
            Console.Clear();
            Console.WriteLine("Obrigado por jogar! Até a próxima!\n");
            return false;
        }
        else
        {
            Console.WriteLine("Opção inválida! Por favor, digite 's' para sim ou 'n' para não.\n");
            Console.ReadLine();
            return Retry();
        }
    }
}