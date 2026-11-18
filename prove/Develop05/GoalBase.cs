using System;

public abstract class GoalBase
{

    // Attributes
    protected string _goalName;
    protected string _description;
    protected int _points;
    public string GetName()
    {
        return _goalName;
    }
    // Behaviors
    public virtual void SetGoalInfo()
    {
        Console.Write("What is the name of your goal? ");
        _goalName = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        _description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        _points = int.Parse(Console.ReadLine());
    }

    public virtual void LoadFromParts(string[] parts)
    {
        _goalName = parts[1];
        _description = parts[2];
        _points = int.Parse(parts[3]);
    }
    public virtual string GetDetailsString()
    {
        string checkbox = IsComplete() ? "[X]" : "[ ]";   // se completa "[X]", senão "[ ]"
        return $"{checkbox} {_goalName} ({_description})";
    }
    public abstract int RecordEvent();                 // devolve os pontos ganhos
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();  // linha para salvar no arquivo
}