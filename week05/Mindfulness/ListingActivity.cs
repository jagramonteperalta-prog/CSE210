using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    public ListingActivity() : base(
        "Listing Activity",
        "This activity will help you reflect on the good things in your life.",
    0)
    {
        
    }

    private void InitializePrompts()
    {
        _prompts.Add("Who are people that you appreciate?");
        _prompts.Add("What are personal strengths you have?");
        _prompts.Add("Who have you helped this week?");
        _prompts.Add("When have you felt the Holy Ghost this month?");
        _prompts.Add("Who are some people that you have helped this year?");
        _prompts.Add("When have you felt that you were being guided by the Spirit?");
    }

    private string GetRandomPrompt()
    {
        Random random = new Random ();
        int index = random.Next(_prompts.Count);

        return _prompts[index];
    }

    public void Run()
    {
        DisplayStartingMessage();
        InitializePrompts();

        string prompt = GetRandomPrompt();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can to the following prompt:");
        Console.WriteLine(prompt);

        DateTime startTime = DateTime.Now;
        int count = 0;

        while ((DateTime.Now - startTime).TotalSeconds < GetDuration())
        {
            Console.Write(">");
            string response = Console.ReadLine();

            count++;
        }

        Console.WriteLine();
        Console.WriteLine($"You listed {count} items!");

        DisplayEndingMessage();
    }
}