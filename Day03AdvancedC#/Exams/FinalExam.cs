using Day03AdvancedC_.Subjects;

namespace Day03AdvancedC_.Exams
{
    public class FinalExam : Exam
    {
        public FinalExam(double timeLimit, int numberOfQuestions, Subject subject) : base(timeLimit, numberOfQuestions, subject)
        {
        }

        public string? Semester { get; set; }
        public string? Year { get; set; }
    }
}
