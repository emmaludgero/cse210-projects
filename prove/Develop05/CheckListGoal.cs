using System;

public class ChecklistGoal : GoalBase
{

    private int _times;
    private int _bonus;
    private int _timesCompleted = 0;
    public override void SetGoalInfo()
    {
        base.SetGoalInfo();   // faz as 3 perguntas comuns

        Console.Write("How many times does this goal need to be accomplished for a bonus? ");
        _times = int.Parse(Console.ReadLine());

        Console.Write("What is the bonus for accomplishing it that many times? ");
        _bonus = int.Parse(Console.ReadLine());
    }
    public override int RecordEvent()
    {
        _timesCompleted++;
        if (_timesCompleted == _times)
        {
            return _points + _bonus;
        }
        return _points;
    }

    public override bool IsComplete()
    {
        return _timesCompleted >= _times;
    }

    public override string GetDetailsString()
    {
        return base.GetDetailsString() + $" -- Currently completed: {_timesCompleted}/{_times}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal,{_goalName},{_description},{_points},{_bonus},{_times},{_timesCompleted}";
    }

    public override void LoadFromParts(string[] parts)
    {
        base.LoadFromParts(parts);
        _bonus = int.Parse(parts[4]);
        _times = int.Parse(parts[5]);
        _timesCompleted = int.Parse(parts[6]);
    }
}