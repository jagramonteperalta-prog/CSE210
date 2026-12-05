using System;
using System.Collections.Generic;
public class ReflectionActivity : Activity
{

    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();
    private Random _random = new Random();
    public ReflectionActivity() : base(
        "Reflection Activity",
        "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.",
        0)
    {

    }

    private void InitializePrompts()
    {
        _prompts.Add("Think of a time when you stood up for someone else.");
        _prompts.Add("Think of a time when you did something difficult.");
        _prompts.Add("Think of a time when you helped someone in need.");
        _prompts.Add("Think of a time when you overcame a challenge.");
        _prompts.Add("Think of a time when you accomplished something meaningful.");
    }

    private void InitializeQuestions()
    {
        _questions.Add("Why was this experience meaningful to you?");
        _questions.Add("What did you learn from this experience?");
        _questions.Add("How did you feel afterward?");
        _questions.Add("What made this experience challenging?");
        _questions.Add("How did you overcome the challenge?");
        _questions.Add("What strengths did you discover about yourself?");
        _questions.Add("How can you apply what you learned in the future?");
    }

    private string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }

    private string GetRandomQuestion()
    {
        int index = _random.Next(_questions.Count);
        return _questions[index];
    }

    public void Run()
    {
        DisplayStartingMessage();

        InitializePrompts();
        InitializeQuestions();

        string prompt = GetRandomPrompt();
        Console.WriteLine();
        Console.WriteLine(prompt);

        ShowSpinner(5);

        int elapsedTime = 0;

        while (elapsedTime < GetDuration())
        {
            string question = GetRandomQuestion();

            Console.WriteLine();
            Console.WriteLine(question);

            ShowSpinner(5);

            elapsedTime += 5;
        }

        DisplayEndingMessage();
    }
}