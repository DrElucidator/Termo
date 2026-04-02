class Program
{
    static void Main(string[] args)
    {
        ShowHeader();
        RunGame();
        Retry();
    }
    static void ShowHeader()
    {
        System.Console.WriteLine("Bem vindo ao jogo Termo!");
        System.Console.WriteLine("O objetivo é adivinhar a palavra secreta, letra por letra ou escrevendo a palavra, antes que as chances acabem!");
        System.Console.WriteLine("Boa sorte!");
    }
    static int SortWord()
    {
        Random Sorted = new();
        int Num = Sorted.Next(0, 4);
        return Num;
    }
    static string GetWord(int Num)
    {
        string[]Words = new string[] {"TERMO", "MORNO", "MASSA", "MORSA", "CAUSA"};
        return Words[Num];
    }
    static void RunGame()
    {
        System.Console.WriteLine($"A palavra secreta é {GetWord(SortWord())}");
    }
    static void Retry()
    {
        System.Console.WriteLine("Deseja jogar novamente? [s/n]: ");
        string? opcaoContinuar = System.Console.ReadKey().KeyChar.ToString();
        if (opcaoContinuar?.ToLower() != "S")
        {
            System.Console.Clear();
            System.Console.WriteLine("Obrigado por jogar! Até a próxima!");
            return;
        }
    }
}