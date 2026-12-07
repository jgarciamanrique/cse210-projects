using System;
using System.Collections.Generic;
using System.Threading;

public class ListingActivity : Activity
{
    private string[] _prompts =
    {
        "Who are people that you appreciate?",
        "What are personal strengths that you have?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "What are things that you are grateful for?"
    };

    public ListingActivity()
        : base("Listing Activity", "This activity will help you reflect on the good things in your life by listing them.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Random random = new Random();
        int promptIndex = random.Next(_prompts.Length);

        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine();
        Console.WriteLine(_prompts[promptIndex]);
        Console.WriteLine();

        Console.Write("You may begin in: ");
        ShowCountDown(5);

        Console.WriteLine();
        Console.WriteLine("Start listing:");
        Console.Write("> ");

        int duration = GetDuration();
        DateTime startTime = DateTime.Now;
        List<string> responses = new List<string>();
        string currentResponse = "";

        while ((DateTime.Now - startTime).TotalSeconds < duration)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(currentResponse))
                    {
                        responses.Add(currentResponse);
                        currentResponse = "";
                    }

                    Console.WriteLine();
                    Console.Write("> ");
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (currentResponse.Length > 0)
                    {
                        currentResponse = currentResponse.Substring(0, currentResponse.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    currentResponse += key.KeyChar;
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        if (!string.IsNullOrWhiteSpace(currentResponse))
        {
            responses.Add(currentResponse);
        }

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"You listed {responses.Count} items!");

        DisplayEndingMessage();
    }
}
