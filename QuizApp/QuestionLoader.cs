using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class QuestionLoader
{
    public static List<QuizQuestion> LoadQuestions(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<QuizQuestion>>(json);
    }
}
