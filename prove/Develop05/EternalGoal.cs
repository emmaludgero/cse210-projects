using System;

public class EternalGoal : GoalBase
{
    private int _timesCompleted = 0;
    public override int RecordEvent()
    {
        _timesCompleted++;   // count this time
        return _points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal,{_goalName},{_description},{_points},{_timesCompleted}";
    }
    public override string GetDetailsString()
    {
        return base.GetDetailsString() + $" -- Completed {_timesCompleted} times";
    }
    public override void LoadFromParts(string[] parts)
    {
        base.LoadFromParts(parts);

        // Files saved before this change don't have the count, so check first
        if (parts.Length > 4)
        {
            _timesCompleted = int.Parse(parts[4]);
        }
    }
}