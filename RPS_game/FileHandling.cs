using System;
using System.Collections.Generic;
using System.Text.Json;

namespace RPS_game;

public static class JsonHelper
{
    public const string SCOREBOARD_FILENAME = "scoreboard1.json";

    private static JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    public static void saveScores<T>(string filePath, T collectingPoints)
    {

        try
        {
            string directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(collectingPoints, options);
            File.WriteAllText(filePath, json);
        }
        catch (Exception e)
        {
            throw new Exception($"Error saving to JSON file: {e.Message}", e);
        }
    }

    //
    public static ScoreData loadScores(string filePath)
    {
        string fileContent = File.ReadAllText(filePath);
        try
        {

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File does not exist!");
            }
            else if (string.IsNullOrEmpty(fileContent))
            {
                throw new Exception("File is empty!");
            }
            else
            {
                var json = File.ReadAllText(filePath);
                ScoreData scores = JsonSerializer.Deserialize<ScoreData>(json, options);

                if (scores == null)
                {
                    throw new Exception("Deserialized scores are null");
                }

                return scores;
            }


        }
        catch (Exception e)
        {
            throw new Exception($"Error loading scores: {e.Message}", e);
        }
        }




    //string filePath = @"C:\Users\abril\source\repos\RPS_game\results.txt";

    //File.Create(filePath).Close();

    //if (File.Exists(filePath));
    //{
    //   // Console.WriteLine("File exists!");

    //    string[] lines = File.ReadAllLines(filePath);
    //    foreach (string line in lines)
    //    {
    //        Console.WriteLine(line);
    //    }
    //}
    //else { Console.WriteLine("Error with creating or reading file content"); }



    //public static void addWins()
    //{

    //    string test = "fish tacos";
    //    string filePath = @"C:\Users\abril\source\repos\RPS_game\results.txt";

    //    var text = new StringBuilder();
    //    foreach (string s in File.ReadAllLines(filePath))
    //    {
    //        text.AppendLine(s.Replace("Player: ", "Player: " + test));


    //    }
    //    using (var file = new StreamWriter(File.Create(filePath)))
    //    {
    //        file.Write(text.ToString());
    //    }

}


