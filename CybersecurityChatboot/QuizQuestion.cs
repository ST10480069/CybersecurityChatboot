// QuizQuestion.cs
// This class represents ONE quiz question

public class QuizQuestion
{
    public string Question { get; set; }      // the question text
    public string[] Options { get; set; }     // the answer choices (A, B, C, D)
    public int CorrectIndex { get; set; }     // index of correct answer (0=A, 1=B, 2=C, 3=D)
    public string Explanation { get; set; }   // explanation shown after answering
}