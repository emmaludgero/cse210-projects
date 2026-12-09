using System;

public class Menu {

    // Attributes
    private List<Goal> _goals = new List<Goal>();

    // Constructor
    public Menu () {
        // Nothing to set up: _goals starts as an empty list
    }

    // Behaviors

    public void Run() {
        DisplayWelcome();

        string choice = "";
        while (choice != "4")
        {
            DisplayOptions();
            choice = Console.ReadLine();
            Console.WriteLine("");

            if (choice == "1")
            {
                CreateNewGoal();
            }
            else if (choice == "2")
            {
                DisplayGoals();
            }
            else if (choice == "3")
            {
                ReportGoalCompleted();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye! Good luck with your goals!");
            }
            else
            {
                Console.WriteLine("Please choose 1, 2, 3 or 4.\r\n");
            }
        }
    }

    private void DisplayWelcome() {
        Console.WriteLine("");
        Console.WriteLine("=================================================================");
        Console.WriteLine("");
        Console.WriteLine("        S     M     A     R     T     E     R");
        Console.WriteLine("");
        Console.WriteLine("              Welcome to SMARTER Goals Creator!");
        Console.WriteLine("");
        Console.WriteLine("=================================================================");
        Console.WriteLine("");
        Console.WriteLine("A SMARTER goal is:");
        Console.WriteLine("  S - Specific");
        Console.WriteLine("  M - Measurable");
        Console.WriteLine("  A - Achievable");
        Console.WriteLine("  R - Relevant");
        Console.WriteLine("  T - Timebound");
        Console.WriteLine("  E - Evaluated   (after you complete the goal)");
        Console.WriteLine("  R - Rewarded    (after you complete the goal)");
        Console.WriteLine("");
    }

    private void DisplayOptions() {
        Console.WriteLine("Menu Options:");
        Console.WriteLine("  1. Create a new goal");
        Console.WriteLine("  2. Display my goals");
        Console.WriteLine("  3. Report goal completed");
        Console.WriteLine("  4. Quit");
        Console.Write("Select a choice from the menu: ");
    }

    private void CreateNewGoal() {
        Console.WriteLine("First, let's define your goal name!\r\n");
        Console.Write("What will be your goal name? ");
        string goalName = Console.ReadLine();
        Console.WriteLine("Alright!\r\n");

        Goal goal = new Goal(goalName);
        goal.CreateGoal();
        _goals.Add(goal);
    }

    private void DisplayGoals() {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet. Choose 1 to create one.\r\n");
            return;
        }

        foreach (Goal goal in _goals)
        {
            goal.DisplayFinalGoal();
        }
    }

    private void ReportGoalCompleted() {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet. Choose 1 to create one.\r\n");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            string status = _goals[i].IsCompleted() ? "[X]" : "[ ]";
            Console.WriteLine($"  {i + 1}. {status} {_goals[i].GetName()}");
        }
        Console.Write("Which goal did you complete? ");

        int number;
        if (!int.TryParse(Console.ReadLine(), out number) || number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That is not a goal number.\r\n");
            return;
        }
        Console.WriteLine("");

        Goal goal = _goals[number - 1];
        if (goal.IsCompleted())
        {
            Console.WriteLine("You already reported this goal as completed!\r\n");
            return;
        }

        goal.CompleteGoal();
    }
}
