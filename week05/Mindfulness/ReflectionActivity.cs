using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private string[] _prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something selfless."
    };

    private string[] _questions =
    {
        "Why was this experience meaningful to you?",
        "How did you feel during this experience?",
        "What did you learn from this experience?",
        "How can you apply this experience in the future?",
        "What did this experience teach you about yourself?"
    };

    public ReflectionActivity()
        : base("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Random random = new Random();

        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();

        int promptIndex = random.Next(_prompts.Length);
        Console.WriteLine(_prompts[promptIndex]);

        int duration = GetDuration();
        int elapsed = 0;

        List<int> usedQuestions = new List<int>();

        while (elapsed < duration)
        {
            if (usedQuestions.Count == _questions.Length)
            {
                usedQuestions.Clear();
            }

            int questionIndex;

            do
            {
                questionIndex = random.Next(_questions.Length);
            }
            while (usedQuestions.Contains(questionIndex));

            usedQuestions.Add(questionIndex);

            Console.WriteLine();
            Console.WriteLine(_questions[questionIndex]);

            int pause = Math.Min(5, duration - elapsed);
            ShowSpinner(pause);

            elapsed += pause;
        }

        DisplayEndingMessage();
    }
}
