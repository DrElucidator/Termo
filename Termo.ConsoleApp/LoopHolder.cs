namespace Termo.ConsoleApp;

public static class LoopHolder
{
    public static bool Retry()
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