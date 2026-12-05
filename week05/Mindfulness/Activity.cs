using System;
using System.Threading;
using System.Collections.Generic;

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description, int duration)
    {
        _name = name;
        _description = description;
        _duration = duration;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name}.");
        Console.WriteLine(_description);
        Console.WriteLine();

        Console.Write("How long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Good Job!");
        Console.WriteLine($"You have completed another {_duration} seconds of the {_name}.");
    }

    public void Pause(int seconds)
    {
        Thread.Sleep(seconds * 1000);
    }

    public void ShowCountDown(int count)
    {
        for (int i = count; i > 0; i--)
        {
            Console.WriteLine(i);
            Pause(1);
        }
    }

    public int GetDuration()
    {
        return _duration;
    }

    public void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string>();
        animation.Add("|");
        animation.Add("/");
        animation.Add("-");
        animation.Add("\\");

        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        int i = 0;

        while (DateTime.Now < endTime)
        {
            string symbol = animation[i];

            Console.Write(symbol);
            Thread.Sleep(250);
            Console.Write("\b");

            i++;

            if (i >= animation.Count)
            {
                i = 0;
            }
        }
    }
}