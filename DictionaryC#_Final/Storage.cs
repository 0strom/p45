using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System.Text.Json;
namespace DictionaryCSharp_Final;

public class Storage
{
   
    private readonly string folderPath;
    private readonly string exportFolderPath;

    public Storage(string baseFolder = "DictionariesData")
    {
       
        folderPath = Path.Combine(AppContext.BaseDirectory, baseFolder, "Dictionaries");
        exportFolderPath = Path.Combine(AppContext.BaseDirectory, baseFolder, "Exports");

       
        Directory.CreateDirectory(folderPath);
        Directory.CreateDirectory(exportFolderPath);
    }

    
    public bool SaveDictionary(LanguageDictionary dictionary, out string message)
    {
        if (dictionary == null || string.IsNullOrWhiteSpace(dictionary.Name))
        {
            message = "Dictionary name cannot be empty.";
            return false;
        }

        try
        {
            string fileName = MakeSafeFileName(dictionary.Name) + ".json";
            string fullPath = Path.Combine(folderPath, fileName);

          
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonText = JsonSerializer.Serialize(dictionary, options);
            File.WriteAllText(fullPath, jsonText, Encoding.UTF8);

            message = "Dictionary saved to: " + fullPath;
            return true;
        }
        catch (Exception ex)
        {
            message = "Could not save dictionary: " + ex.Message;
            return false;
        }
    }


    public List<LanguageDictionary> LoadAllDictionaries(out List<string> warnings)
    {
        var result = new List<LanguageDictionary>();
        warnings = new List<string>();

        if (!Directory.Exists(folderPath))
        {
            return result;
        }


        string[] files = Directory.GetFiles(folderPath, "*.json");

        foreach (string file in files)
        {
            try
            {
                string jsonText = File.ReadAllText(file, Encoding.UTF8);
                var loaded = JsonSerializer.Deserialize<LanguageDictionary>(jsonText);

                if (loaded != null && !string.IsNullOrWhiteSpace(loaded.Name))
                {
                    ////Json load
                    var normalizedWords = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                    foreach (var pair in loaded.Words)
                    {
                        var cleanList = new List<string>();
                        foreach (var tr in pair.Value)
                        {
                            string trimmed = (tr ?? "").Trim();
                            if (!string.IsNullOrWhiteSpace(trimmed))
                            {
                                cleanList.Add(trimmed);
                            }
                        }

                        if (cleanList.Count > 0)
                        {
                            normalizedWords[pair.Key.Trim()] = cleanList;
                        }
                    }

                    loaded.Name = loaded.Name.Trim();
                    loaded.Words = normalizedWords;
                    result.Add(loaded);
                }
                else
                {
                    warnings.Add("Skipped empty or invalid dictionary file: " + Path.GetFileName(file));
                }
            }
            catch (Exception ex)
            {
                warnings.Add("Failed to read file " + Path.GetFileName(file) + ": " + ex.Message);
            }
        }

        return result;
    }

   
    public bool ExportWordToFile(LanguageDictionary dictionary, string word, out string message)
    {
        if (dictionary == null)
        {
            message = "No dictionary selected.";
            return false;
        }

        string exportText = dictionary.BuildExportText(word);
        if (string.IsNullOrWhiteSpace(exportText))
        {
            message = "Word was not found in this dictionary, nothing exported.";
            return false;
        }

        try
        {
            string safeDict = MakeSafeFileName(dictionary.Name);
            string safeWord = MakeSafeFileName(word);
            string fileName = safeDict + "_" + safeWord + "_export.txt";
            string fullPath = Path.Combine(exportFolderPath, fileName);

            File.WriteAllText(fullPath, exportText, Encoding.UTF8);

            message = "Exported to: " + fullPath;
            return true;
        }
        catch (Exception ex)
        {
            message = "Could not export word: " + ex.Message;
            return false;
        }
    }

    private static string MakeSafeFileName(string name)
    {
        string cleaned = (name ?? "item").Trim();
        char[] invalidChars = Path.GetInvalidFileNameChars();

        var builder = new StringBuilder();
        foreach (char ch in cleaned)
        {
            bool isInvalid = false;
            foreach (char bad in invalidChars)
            {
                if (ch == bad)
                {
                    isInvalid = true;
                    break;
                }
            }

            if (isInvalid || char.IsWhiteSpace(ch))
            {
                builder.Append('_');
            }
            else
            {
                builder.Append(ch);
            }
        }

        string result = builder.ToString().Trim('_');
        if (string.IsNullOrWhiteSpace(result))
        {
            return "dictionary";
        }

        return result;
    }
}