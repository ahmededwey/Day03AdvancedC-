namespace Day03AdvancedC_.Questions
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string header, string body, decimal marks, string[]? choices, string? correctAnswer) :
            base(header, body, marks, choices, correctAnswer)
        {
        }
    }
}
