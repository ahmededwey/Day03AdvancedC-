namespace Day03AdvancedC_.Questions
{
    public abstract class Question 
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public decimal Marks { get; set; }
        public string[]? Choices { get; set; }
        public string? CorrectAnswer { get; set; }

        protected Question(string header, string body, decimal marks, string[]? choices, string? correctAnswer)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Choices = choices;
            CorrectAnswer = correctAnswer;
        }

        public virtual bool CheckAnswer(string userAnswer)
        {
            return string.Equals(userAnswer?.Trim(), CorrectAnswer?.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return $"{Header}\n{Body}\nMarks: {Marks}\nChoices: {string.Join(", ", Choices ?? Array.Empty<string>())}\n";
        }
    }
}
