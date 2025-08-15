using System;
using System.Collections.Generic;
using System.Diagnostics;

class Program
{
    class Question
    {
        public string Body { get; set; }
        public int Marks { get; set; }
        public List<string> Choices { get; set; }
        public int CorrectChoiceIndex { get; set; }
        public bool IsTrueFalse { get; set; }
    }

    static void Main()
    {

        int totalScore = 0;
        int userScore = 0;

        Console.WriteLine("type of the exam (1 for Practical | 2 for Final)");
        int examType = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the exam time between 30 and 180");
        int examTime = int.Parse(Console.ReadLine());
        if (examTime < 30 || examTime > 180)
        {
            Console.WriteLine("out of range (30-180)");
            return;
        }

        Console.WriteLine("Enter number of questions ");
        int numQuestions = int.Parse(Console.ReadLine());

        List<Question> questions = new List<Question>();

        for (int i = 0; i < numQuestions; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Question {i + 1}: Choose type 1 for MCQ || 2 for True/False");
            int qType = int.Parse(Console.ReadLine());

            Question q = new Question();
            q.IsTrueFalse = (qType == 2);

            Console.WriteLine("Enter question body ");
            q.Body = Console.ReadLine();

            if (!q.IsTrueFalse)
            {
                q.Choices = new List<string>();
                for (int c = 0; c < 3; c++)
                {
                    Console.WriteLine($"Enter choice {c + 1} ");
                    q.Choices.Add(Console.ReadLine());
                }
                Console.WriteLine("Enter the correct answer number (1 to 3) ");
                q.CorrectChoiceIndex = int.Parse(Console.ReadLine()) - 1;
            }
            else
            {
                q.Choices = new List<string> { "True", "False" };
                Console.WriteLine("Enter the correct answer (1: True , 2: False) ");
                q.CorrectChoiceIndex = int.Parse(Console.ReadLine()) - 1;
            }

            Console.WriteLine("Enter marks for this question ");
            q.Marks = int.Parse(Console.ReadLine());

            questions.Add(q);
            Console.WriteLine();

        }

        Console.WriteLine("Do you want to start the exam? (Y/N)");
        string start = Console.ReadLine().ToUpper();
        if (start != "Y") return;



        Stopwatch stopwatch = new Stopwatch();
        stopwatch.Start();

        foreach (var q in questions)
        {

            Console.WriteLine(q.Body);

            for (int i = 0; i < q.Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {q.Choices[i]}");
            }

            Console.Write("Your answer ");
            int answer = int.Parse(Console.ReadLine()) - 1;
            Console.WriteLine();

            totalScore += q.Marks;
            if (answer == q.CorrectChoiceIndex)
            {
                userScore += q.Marks;
            }
            Console.WriteLine("----------------------------");
        }

        stopwatch.Stop();

        Console.WriteLine($"Your score: {userScore} out of {totalScore}");
        Console.WriteLine($"Time taken: {stopwatch.Elapsed.Minutes} minutes and {stopwatch.Elapsed.Seconds} seconds");
    }
}
