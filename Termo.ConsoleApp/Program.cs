namespace Termo.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        UI.ShowHeader();
        do
        {
            int SortedWord = Game.SortWord();
            string SecretWord = Game.GetWord(SortedWord);
            UI.ShowLetter(SecretWord);
            Game.RunGame(SecretWord);
        } while (LoopHolder.Retry());
    }
}