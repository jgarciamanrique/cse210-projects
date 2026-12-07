using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayScore()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void ListGoals()
    {
        Console.WriteLine("Your Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordGoal(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int points = _goals[index].RecordEvent();
        _score += points;

        Console.WriteLine($"You earned {points} points!");
    }

    public void SaveGoals(string filename)
    {
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                string description = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(goal.GetDescription()));

                outputFile.WriteLine(
                    $"{goal.GetStringRepresentation()}|{description}");
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals(string filename)
    {
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("File is empty.");
            return;
        }

        try
        {
            int loadedScore = int.Parse(lines[0]);
            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string description = "";

                if (parts[0] == "SimpleGoal" && parts.Length > 4)
                {
                    description = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[4]));
                }
                else if (parts[0] == "EternalGoal" && parts.Length > 3)
                {
                    description = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[3]));
                }
                else if (parts[0] == "ChecklistGoal" && parts.Length > 6)
                {
                    description = Encoding.UTF8.GetString(
                        Convert.FromBase64String(parts[6]));
                }

                if (parts[0] == "SimpleGoal")
                {
                    SimpleGoal goal = new SimpleGoal(
                        parts[1],
                        description,
                        int.Parse(parts[2]));

                    if (bool.Parse(parts[3]))
                    {
                        goal.RecordEvent();
                    }

                    loadedGoals.Add(goal);
                }
                else if (parts[0] == "EternalGoal")
                {
                    EternalGoal goal = new EternalGoal(
                        parts[1],
                        description,
                        int.Parse(parts[2]));

                    loadedGoals.Add(goal);
                }
                else if (parts[0] == "ChecklistGoal")
                {
                    ChecklistGoal goal = new ChecklistGoal(
                        parts[1],
                        description,
                        int.Parse(parts[2]),
                        int.Parse(parts[4]),
                        int.Parse(parts[5]));

                    int completed = int.Parse(parts[3]);

                    for (int j = 0; j < completed; j++)
                    {
                        goal.RecordEvent();
                    }

                    loadedGoals.Add(goal);
                }
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals loaded successfully.");
        }
        catch (Exception)
        {
            Console.WriteLine("Error loading goals. Please check the file.");
        }
    }
}
