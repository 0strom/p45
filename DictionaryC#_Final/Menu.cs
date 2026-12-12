using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DictionaryCSharp_Final;

public class Menu
{

    private readonly List<LanguageDictionary> dictionaries;
    private readonly Storage storage;
    private LanguageDictionary? currentDictionary;
    public Menu(List<LanguageDictionary> loadedDictionaries, Storage storageService)
    {
        dictionaries = loadedDictionaries;
        storage = storageService;

        // Pick the first dictionary automatically if any exist
        if (dictionaries.Count > 0)
        {
            currentDictionary = dictionaries[0];
        }

    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("*DICTIONARY*");
            ShowActiveDictionaryInfo();
            Console.WriteLine("1) Create a new dictionary");
            Console.WriteLine("2) Choose an existing dictionary");
            Console.WriteLine("3) Manage words and translations");
            Console.WriteLine("4) Search word translation");
            Console.WriteLine("5) Export word and translations to a file");
            Console.WriteLine("6) Save all dictionaries");
            Console.WriteLine("0) Exit");

            int choice = ReadInt("Choose an option: ");

            switch (choice)
            {
                case 1:
                    CreateDictionaryMenu();
                    break;
                case 2:
                    ChooseDictionaryMenu();
                    break;
                case 3:
                    WordsSubmenu();
                    break;
                case 4:
                    SearchWordMenu();
                    break;
                case 5:
                    ExportWordMenu();
                    break;
                case 6:
                    SaveAllDictionaries();
                    break;
                case 0:
                    SaveAllDictionaries();
                    return;
                default:
                    Console.WriteLine("Unknown option. Please try again.");
                    break;
            }
        }
    }

   
    private void CreateDictionaryMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("CREATE DICTIONARY");
            Console.WriteLine("1) Enter dictionary name (Eng-UA)");
            Console.WriteLine("0) Back to previous menu");

            int choice = ReadInt("Choose an option: ");

            if (choice == 0)
            {
                return;
            }

            if (choice != 1)
            {
                Console.WriteLine("Unknown option.");
                continue;
            }

            string dictName = ReadNonEmpty("Enter dictionary type/name: ");

            LanguageDictionary? existing = FindDictionaryByName(dictName);
            if (existing != null)
            {
                currentDictionary = existing;
                Console.WriteLine("A dictionary with this name already exists. Switched to it.");
                return;
            }

            var newDict = new LanguageDictionary
            {
                Name = dictName
            };

            dictionaries.Add(newDict);
            currentDictionary = newDict;

        
            storage.SaveDictionary(newDict, out string saveMessage);
            Console.WriteLine("Dictionary created and active now.");
            Console.WriteLine(saveMessage);
            return;
        }
    }

  
    private void ChooseDictionaryMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("CHOOSE DICTIONARY");

            if (dictionaries.Count == 0)
            {
                Console.WriteLine("No dictionaries available yet");
                Console.WriteLine("0) Back to previous menu");
                ReadInt("Press 0 to go back: ");
                return;
            }

            for (int i = 0; i < dictionaries.Count; i++)
            {
                string marker = (dictionaries[i] == currentDictionary) ? " [IS ACTIVE]" : "";
                Console.WriteLine((i + 1) + ". " + dictionaries[i].Name + " (" + dictionaries[i].Words.Count + " words)" + marker);
            }
            Console.WriteLine("0) Back to previous menu");

            int choice = ReadInt("Choose a dictionary number: ");

            if (choice == 0)
            {
                return;
            }

            if (choice >= 1 && choice <= dictionaries.Count)
            {
                currentDictionary = dictionaries[choice - 1];
                Console.WriteLine("Selected dictionary: " + currentDictionary.Name);
                return;
            }

            Console.WriteLine("Invalid choice. Try again");
        }
    }

  
    private void WordsSubmenu()
    {
        while (true)
        {
            if (currentDictionary == null)
            {
                Console.WriteLine("No active dictionary. You need to create or choose one.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(" WORDS & TRANSLATIONS (" + currentDictionary.Name + ")");
            Console.WriteLine("1) Add word and translation");
            Console.WriteLine("2) Replace word");
            Console.WriteLine("3) Replace translation");
            Console.WriteLine("4) Delete word (removes all its translations)");
            Console.WriteLine("5) Delete one translation");
            Console.WriteLine("6) Show all words in this dictionary");
            Console.WriteLine("0) Back to previous menu");

            int choice = ReadInt("Choose an option: ");
            switch (choice)
            {
                case 0:
                    return;

                case 1:
                    {
                        string word = ReadNonEmpty("Enter word or phrase: ");
                        string translation = ReadNonEmpty("Enter translation: ");

                        if (currentDictionary.AddTranslation(word, translation, out string msg))
                        {
                            storage.SaveDictionary(currentDictionary, out _);
                        }
                        Console.WriteLine(msg);
                        break;
                    }

                case 2:
                    {
                        string oldWord = ReadNonEmpty("Enter word to replace: ");
                        string newWord = ReadNonEmpty("Enter new word: ");

                        if (currentDictionary.ReplaceWord(oldWord, newWord, out string msg))
                        {
                            storage.SaveDictionary(currentDictionary, out _);
                        }
                        Console.WriteLine(msg);
                        break;
                    }

                case 3:
                    {
                        string word = ReadNonEmpty("Enter word: ");

                        
                        if (currentDictionary.FindWord(word, out string foundWord, out var list))
                        {
                            Console.WriteLine("Current translations for " + foundWord + ":");
                            for (int i = 0; i < list.Count; i++)
                            {
                                Console.WriteLine("  - " + list[i]);
                            }
                        }

                        string oldTranslation = ReadNonEmpty("Enter translation to replace: ");
                        string newTranslation = ReadNonEmpty("Enter new translation: ");

                        if (currentDictionary.ReplaceTranslation(word, oldTranslation, newTranslation, out string msg))
                        {
                            storage.SaveDictionary(currentDictionary, out _);
                        }
                        Console.WriteLine(msg);
                        break;
                    }

                case 4:
                    {
                        string word = ReadNonEmpty("Enter word to delete: ");

                        if (currentDictionary.RemoveWord(word, out string msg))
                        {
                            storage.SaveDictionary(currentDictionary, out _);
                        }
                        Console.WriteLine(msg);
                        break;
                    }

                case 5:
                    {
                        string word = ReadNonEmpty("Enter word: ");

                        if (currentDictionary.FindWord(word, out string foundWord, out var list))
                        {
                            Console.WriteLine("Translations for " + foundWord + ":");
                            for (int i = 0; i < list.Count; i++)
                            {
                                Console.WriteLine("  - " + list[i]);
                            }
                        }

                        string translation = ReadNonEmpty("Enter translation to delete: ");

                        if (currentDictionary.RemoveTranslation(word, translation, out string msg))
                        {
                            storage.SaveDictionary(currentDictionary, out _);
                        }
                        Console.WriteLine(msg);
                        break;
                    }

                case 6:
                    {
                        ShowAllWords(currentDictionary);
                        break;
                    }

                default:
                    Console.WriteLine("Unknown option. Please try again.");
                    break;
            }
        }
    }

    private void SearchWordMenu()
    {
        while (true)
        {
            if (currentDictionary == null)
            {
                Console.WriteLine("No active dictionary. Create or choose one first.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine(" SEARCH WORD (" + currentDictionary.Name + ")");
            Console.WriteLine("1) Search by word or phrase");
            Console.WriteLine("0) Back to previous menu");

            int choice = ReadInt("Choose an option: ");
            if (choice == 0)
            {
                return;
            }

            if (choice != 1)
            {
                Console.WriteLine("Unknown option");
                continue;
            }

            string word = ReadNonEmpty("Enter word or phrase to search: ");

            if (currentDictionary.FindWord(word, out string foundWord, out var translations))
            {
                Console.WriteLine("Found: " + foundWord);
                Console.WriteLine("Translations:");
                for (int i = 0; i < translations.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ". " + translations[i]);
                }
            }
            else
            {
                Console.WriteLine("Word was not found in " + currentDictionary.Name + ".");
            }
        }

    }

    
    private void ExportWordMenu()
    {
        while (true)
        {
            if (currentDictionary == null)
            {
                Console.WriteLine("No active dictionary. Create or choose one first.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("EXPORT WORD (" + currentDictionary.Name + ")");
            Console.WriteLine("1) Export a word and its translations to a file");
            Console.WriteLine("0) Back to previous menu");


            int choice = ReadInt("Choose an option: ");
            if (choice == 0)
            {
                return;
            }

            if (choice != 1)
            {
                Console.WriteLine("Unknown option.");
                continue;
            }

            string word = ReadNonEmpty("Enter word or phrase to export: ");
            storage.ExportWordToFile(currentDictionary, word, out string message);
            Console.WriteLine(message);
        }
    }

    
    private void SaveAllDictionaries()
    {
        if (dictionaries.Count == 0)
        {
            Console.WriteLine("Nothing to save");
            return;
        }

        int savedCount = 0;
        foreach (var dict in dictionaries)
        {
            if (storage.SaveDictionary(dict, out _))
            {
                savedCount++;
            }
        }

        Console.WriteLine("Saved " + savedCount + " of " + dictionaries.Count + " dictionaries");
    }


    private static void ShowAllWords(LanguageDictionary dict)
    {
        Console.WriteLine();
        Console.WriteLine("Words in " + dict.Name + ":");

        if (dict.Words.Count == 0)
        {
            Console.WriteLine("  (empty)");
            return;
        }

        foreach (var pair in dict.Words)
        {
            string joined = string.Join(", ", pair.Value);
            Console.WriteLine("  " + pair.Key + " --- " + joined);
        }
    }

    
    private void ShowActiveDictionaryInfo()
    {
        if (currentDictionary == null)
        {
            Console.WriteLine("Active dictionary: None");
        }
        else
        {
            Console.WriteLine("Active dictionary: " + currentDictionary.Name);
        }
    }

  
    private LanguageDictionary? FindDictionaryByName(string name)
    {
        foreach (var dict in dictionaries)
        {
            if (string.Equals(dict.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return dict;
            }
        }
        return null;
    }


    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number");
        }
    }

    
    private static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Input cannot be empty. Please try again.");
        }
    }
}