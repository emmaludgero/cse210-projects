using System;

public class Menu
{
    private List<GoalBase> _goals = new List<GoalBase>();
    private int _totalPoints = 0;
    public void Start()
    {
        Console.WriteLine("Hi! Welcome to Eternal Quest Program!!!");

        int choice = 0;
        while (choice != 6)
        {
            Console.WriteLine($"\nYou have {_totalPoints} points.\n");
            DisplayMenu();
            choice = SelectOption();

            if (choice == 1) CreateGoal();
            else if (choice == 2) ListGoals();
            else if (choice == 3) SaveGoals();
            else if (choice == 4) LoadGoals();
            else if (choice == 5) RecordEvent();
        }
    }
    public void DisplayMenu()
    {
        Console.WriteLine("Menu Options: \r\n");
        Console.WriteLine("  1. Create New Goal");
        Console.WriteLine("  2. List Goals");
        Console.WriteLine("  3. Save Goals");
        Console.WriteLine("  4. Load Goals");
        Console.WriteLine("  5. Record Event");
        Console.WriteLine("  6. Quit \r\n");
    }
    public int SelectOption()
    {
        Console.Write("Select a choice from the menu: ");
        var choiceString = Console.ReadLine();
        Console.WriteLine("");
        int choice = int.Parse(choiceString);
        return choice;
    }
    // 1
    private void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int type = SelectOption();

        GoalBase goal;   // variável do tipo da BASE...
        if (type == 1) goal = new SimpleGoal();   // ...guardando qualquer filha
        else if (type == 2) goal = new EternalGoal();
        else goal = new ChecklistGoal();

        goal.SetGoalInfo();   // cada tipo faz as perguntas que precisa
        _goals.Add(goal);
    }

    // 2
    private void ListGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    // 3
    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_totalPoints);
            foreach (GoalBase goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved!");
    }

    // 4
    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        // Start fresh, so loading twice doesn't duplicate the goals
        _goals.Clear();

        foreach (string line in File.ReadAllLines(filename))
        {
            string[] parts = line.Split(",");

            if (parts.Length == 1)
            {
                // A line with no commas is the points line
                _totalPoints = int.Parse(parts[0]);
            }
            else
            {
                GoalBase goal;
                if (parts[0] == "SimpleGoal") goal = new SimpleGoal();
                else if (parts[0] == "EternalGoal") goal = new EternalGoal();
                else goal = new ChecklistGoal();

                goal.LoadFromParts(parts);   // each type reads its own parts
                _goals.Add(goal);
            }
        }

        Console.WriteLine("Goals loaded!");
    }
    // 5
    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You don't have any goals yet.");
            return;
        }
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }

        Console.Write("\nWhich goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;

        int points = _goals[index].RecordEvent();   // polimorfismo!
        _totalPoints += points;

        Console.WriteLine($"\nCongratulations! You have earned {points} points");
        Console.WriteLine($"You now have {_totalPoints} points");
    }
}