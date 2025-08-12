using Day03AdvancedC_.Exams;
using Day03AdvancedC_.Questions;
using Day03AdvancedC_.Subjects;

namespace Day03AdvancedC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Subject math = new Subject
            {
                Name = "Mathematics",
                Code = "MATH101",
                Teacher = "Dr. Ali",
                CreditHours = 3
            };

           
           /* PracticeExam practiceExam = 
                new PracticeExam
                ("Ahmed", "S123", 30, 3, math);

          
            practiceExam.Questions.Add(new TrueOrFalseQuestion(
                "Q1", "2 + 2 = 4", 1, "True"));

            practiceExam.Questions.Add(new ChooseOneQuestion(
                "Q2", "What is 5 + 3?", 1, new[] { "6", "7", "8" }, "8"));

            practiceExam.Questions.Add(new ChooseAllQuestion(
                "Q3", "Select even numbers", 2, new[] { "1", "2", "3", "4" }, "2,4"));


            practiceExam.ShowExam(practiceExam);

          
            Console.WriteLine(practiceExam.CalculateScore());
            practiceExam.ShowTheCorrectAnswers();*/
           

            Console.WriteLine("\n--- Now Final Exam ---");

          
            FinalExam finalExam = new FinalExam(timeLimit: 2, 20,  math);

            finalExam.Questions.Add(new TrueOrFalseQuestion(
                "Q1", "10 > 5", 1, "True"));

            finalExam.Questions.Add(new ChooseOneQuestion(
                "Q2", "Square root of 16?", 1, new[] { "2", "3", "4" }, "4"));

            finalExam.ShowExam(finalExam);
            Console.WriteLine(finalExam.CalculateScore());
        }
    }
}
