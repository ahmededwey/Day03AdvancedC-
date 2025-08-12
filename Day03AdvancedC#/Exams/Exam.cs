using Day03AdvancedC_.Questions;
using Day03AdvancedC_.Subjects;

namespace Day03AdvancedC_.Exams
{
    public abstract class Exam
    {
        public double timeLimit { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question>? Questions { get; set; }
        public Subject? subject { get; set; }
        public int Grade { get; set; } = 0;


        public Exam(double timeLimit, int numberOfQuestions, Subject subject)
        {
            this.timeLimit = timeLimit;
            NumberOfQuestions = numberOfQuestions;
            this.subject = subject;
            Questions = new List<Question>();
        }
        public virtual void ShowExam(Exam exam)
        {
            foreach (var Question in exam.Questions ?? [])
            {
                Console.WriteLine(Question);
               var answer=Console.ReadLine()??"";
                if (Question.CheckAnswer(answer))
                {
                    Grade++;
                }

            }
        }

        public virtual string CalculateScore()
        {
            return $"{Grade} Out Of {Questions?.Count}";
        }
    }
}
