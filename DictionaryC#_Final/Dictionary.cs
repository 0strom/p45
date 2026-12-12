using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace DictionaryCSharp_Final;

public class LanguageDictionary
{
   
    public string Name { get; set; } = "";

  
    public Dictionary<string, List<string>> Words { get; set; } = new(StringComparer.OrdinalIgnoreCase);

   
    public bool AddTranslation(string word, string translation, out string message)
    {
       
        word = CleanText(word);
        translation = CleanText(translation);

        if (string.IsNullOrWhiteSpace(word))
        {
            message = "* Word cannot be empty.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(translation))
        {
            message = "* Translation cannot be empty.";
            return false;
        }

   
        if (!Words.TryGetValue(word, out var list))
        {
            list = new List<string>();
            Words[word] = list;
        }

     
        foreach (var item in list)
        {
            if (string.Equals(item, translation, StringComparison.OrdinalIgnoreCase))
            {
                message = "* This translation is already added and saved.";
                return false;
            }
        }

        list.Add(translation);
        message = "Translation added.";
        return true;
    }

    
    public bool ReplaceWord(string oldWord, string newWord, out string message)
    {
        oldWord = CleanText(oldWord);
        newWord = CleanText(newWord);

        if (string.IsNullOrWhiteSpace(oldWord) || string.IsNullOrWhiteSpace(newWord))
        {
            message = "* Both old and new words must not be empty.";
            return false;
        }

       
        if (!Words.TryGetValue(oldWord, out var list))
        {
            message = "* Word was not found.";
            return false;
        }

        if (string.Equals(oldWord, newWord, StringComparison.OrdinalIgnoreCase))
        {
            Words.Remove(oldWord);
            Words[newWord] = list;
            message = "* Word updated.";
            return true;
        }

        if (Words.TryGetValue(newWord, out var existingList))
        {
            foreach (var item in list)
            {
                bool alreadyThere = false;
                foreach (var existing in existingList)
                {
                    if (string.Equals(existing, item, StringComparison.OrdinalIgnoreCase))
                    {
                        alreadyThere = true;
                        break;
                    }
                }

                if (!alreadyThere)
                {
                    existingList.Add(item);
                }
            }

            Words.Remove(oldWord);
            message = "* New word already existed, so translations were merged into it.";
            return true;
        }

      
        Words.Remove(oldWord);
        Words[newWord] = list;
        message = "* Word replaced.";
        return true;
    }

    public bool ReplaceTranslation(string word, string oldTranslation, string newTranslation, out string message)
    {
        word = CleanText(word);
        oldTranslation = CleanText(oldTranslation);
        newTranslation = CleanText(newTranslation);

        if (string.IsNullOrWhiteSpace(newTranslation))
        {
            message = "* New translation cannot be empty.";
            return false;
        }

        if (!Words.TryGetValue(word, out var list))
        {
            message = "* Word was not found.";
            return false;
        }

    
        int foundIndex = -1;
        for (int i = 0; i < list.Count; i++)
        {
            if (string.Equals(list[i], oldTranslation, StringComparison.OrdinalIgnoreCase))
            {
                foundIndex = i;
                break;
            }
        }

        if (foundIndex < 0)
        {
            message = "* Old translation was not found for this word.";
            return false;
        }

        for (int i = 0; i < list.Count; i++)
        {
            if (i != foundIndex && string.Equals(list[i], newTranslation, StringComparison.OrdinalIgnoreCase))
            {
                message = "* New translation already exists for this word.";
                return false;
            }
        }

        list[foundIndex] = newTranslation;
        message = "* Translation replaced.";
        return true;
    }

    public bool RemoveWord(string word, out string message)
    {
        word = CleanText(word);

        if (string.IsNullOrWhiteSpace(word))
        {
            message = "* Word cannot be empty.";
            return false;
        }

        if (!Words.Remove(word))
        {
            message = "* Word was not found.";
            return false;
        }

        message = "* Word and all its translations were removed.";
        return true;
    }

    public bool RemoveTranslation(string word, string translation, out string message)
    {
        word = CleanText(word);
        translation = CleanText(translation);

        if (!Words.TryGetValue(word, out var list))
        {
            message = "* Word was not found.";
            return false;
        }

     
        if (list.Count <= 1)
        {
            message = "* Cannot delete the last translation. Delete the whole word instead.";
            return false;
        }

        string? foundItem = null;
        foreach (var item in list)
        {
            if (string.Equals(item, translation, StringComparison.OrdinalIgnoreCase))
            {
                foundItem = item;
                break;
            }
        }

        if (foundItem == null)
        {
            message = "* Translation was not found for this word.";
            return false;
        }

        list.Remove(foundItem);
        message = "* Translation removed.";
        return true;
    }

    public bool FindWord(string word, out string foundWord, out List<string> translations)
    {
        word = CleanText(word);

        foreach (var pair in Words)
        {
            if (string.Equals(pair.Key, word, StringComparison.OrdinalIgnoreCase))
            {
                foundWord = pair.Key;
                translations = new List<string>(pair.Value);
                return true;
            }
        }

        foundWord = word;
        translations = new List<string>();
        return false;
    }

    
    public string BuildExportText(string word)
    {
        if (!FindWord(word, out var foundWord, out var translations))
        {
            return "";
        }

        var text = new StringBuilder();
        text.AppendLine("Dictionary: " + Name);
        text.AppendLine("Word: " + foundWord);
        text.AppendLine("Translations:");

        for (int i = 0; i < translations.Count; i++)
        {
            text.AppendLine("  " + (i + 1) + ". " + translations[i]);
        }

        return text.ToString();
    }

  
    private static string CleanText(string? input)
    {
        if (input == null)
        {
            return "";
        }

        return input.Trim();
    }
}