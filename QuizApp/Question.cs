using System.Collections.Generic;

public class QuizQuestion
{
    public string Question { get; set; }   // Matches JSON "Question"
    public List<string> Options { get; set; }
    public int AnswerIndex { get; set; }
}
