using System;
using System.ComponentModel.Design;
using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        int choice = 0;

        while (choice !=7)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Display Score");
            Console.WriteLine("2. Create New Goal");
            Console.WriteLine("3. List Goals");
            Console.WriteLine("4. Record Event");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");

            Console.Write("Select a choice from the menu: ");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                manager.DisplayScore();
            }
            else if (choice == 2)
            {
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. Checklist Goal");

                Console.Write("Which type of goal would you like to create? ");
                int goalChoice = int.Parse(Console.ReadLine());

                if (goalChoice == 1)
                {
                    manager.CreateSimpleGoal();
                }
                else if (goalChoice == 2)
                {
                    manager.CreateEternalGoal();
                }
                else if (goalChoice == 3)
                {
                    manager.CreateChecklistGoal();
                }
                else if (choice == 3)
                {
                    manager.DisplayGoals();
                }
                else if (choice == 4)
                {
                    manager.RecordEvent();
                }
                else if (choice == 5)
                {
                    manager.SaveGoals();
                }
                else if (choice == 6)
                {
                    manager.LoadGoals();
                }

                Console.WriteLine("Goodbye! Thanks for using Eternal Quest.");
            }
        }
    }
}