namespace Day03AdvancedC_.Questions
{
    public class TrueOrFalseQuestion : Question
    {
      
        
            public TrueOrFalseQuestion(string header, string body, decimal marks, string correctAnswer)
                : base(header, body, marks, new string[] { "True", "False" }, correctAnswer)
            {
            }
        

        public override string ToString()
        {
            return $"{Header}\n{Body}\nMarks: {Marks}\nChoices: {string.Join(", ", Choices ?? Array.Empty<string>())}\n";
        }
    }
}
