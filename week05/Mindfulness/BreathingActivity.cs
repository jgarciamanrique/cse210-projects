
using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base("Breathing Activity", "This activity will help you relax by guiding you through slow breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int duration = GetDuration();
        int elapsed = 0;

        while (elapsed < duration)
        {
            int cycleTime = Math.Min(4, duration - elapsed);

            Console.WriteLine();
            Console.Write("Breathe in... ");
            ShowCountDown(cycleTime);
            elapsed += cycleTime;

            if (elapsed < duration)
            {
                cycleTime = Math.Min(4, duration - elapsed);

                Console.WriteLine();
                Console.Write("Breathe out... ");
                ShowCountDown(cycleTime);
                elapsed += cycleTime;
            }
        }

        DisplayEndingMessage();
    }
}
