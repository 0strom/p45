using System.Text;

namespace DictionaryCSharp_Final;

internal class Program
{
    private static void Main()
    {
       
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

       
        var storage = new Storage();
        List<LanguageDictionary> dictionaries = storage.LoadAllDictionaries(out List<string> warnings);
       
        foreach (string warning in warnings)
        {
            Console.WriteLine("Warning: " + warning);
        }

      
        var menu = new Menu(dictionaries, storage);
        menu.Run();

    }
}