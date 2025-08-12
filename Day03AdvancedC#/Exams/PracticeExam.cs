
    using Day03AdvancedC_.Subjects;
    using global::Day03AdvancedC_.Questions;

    namespace Day03AdvancedC_.Exams
    {
        public class PracticeExam : Exam
        {
            public string StudentName { get; set; }
            public string StudentId { get; set; }
            public DateTime StartTime { get; private set; }
            public DateTime EndTime { get; private set; }

            // Constructor
            public PracticeExam(string studentName, string studentId, double timeLimit, int numberOfQuestions, Subject subject)
                : base(timeLimit, numberOfQuestions, subject)
            {
                StudentName = studentName;
                StudentId = studentId;
                Questions = new List<Question>(); 
            }

          
            public override void ShowExam(Exam exam)
            {
                StartTime = DateTime.Now;

                Console.WriteLine($"Student: {StudentName} ({StudentId})");
                Console.WriteLine($"Subject: {subject?.Name} - Code: {subject?.Code}");
                Console.WriteLine($"Exam Start Time: {StartTime}");
                Console.WriteLine(new string('-', 40));

                foreach (var question in exam.Questions ?? [])
                {
                    Console.WriteLine(question);
                    var answer = Console.ReadLine() ?? "";
                    if (question.CheckAnswer(answer))
                    {
                        Grade++;
                    }
                }

                EndTime = DateTime.Now;
                Console.WriteLine($"Exam End Time: {EndTime}");
            }

           
            public void ShowTheCorrectAnswers()
            {
                Console.WriteLine("\n--- Correct Answers ---");
                if (Questions != null && Questions.Count > 0)
                {
                    foreach (var question in Questions)
                    {
                        Console.WriteLine($"Q: {question.Body}");
                        Console.WriteLine($"Correct Answer: {question.CorrectAnswer}");
                    }
                }
                else
                {
                    Console.WriteLine("No questions available.");
                }
            }
        }
    }



