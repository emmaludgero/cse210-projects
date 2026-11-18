using System;

public class SimpleGoal : GoalBase
{
    private bool _isCompleted = false;
    public override int RecordEvent()
    {
        _isCompleted = true;
        return _points;
    }

    public override bool IsComplete()
    {
        return _isCompleted;
    }

    public override string GetStringRepresentation()
    {
        return $"SimpleGoal,{_goalName},{_description},{_points},{_isCompleted}";
    }

    public override void LoadFromParts(string[] parts)
    {
        base.LoadFromParts(parts);              // nome, descrição, pontos
        _isCompleted = bool.Parse(parts[4]);    // o que é só do Simple
    }

}