using System;

public class Goal {

    // Attributes
    private string _goalName;
    private Specific _specific;
    private Measurable _measurable;
    private Achievable _achievable;
    private Relevant _relevant;
    private Timebound _timebound;
    private Evaluate _evaluate;
    private Reward _reward;
    private bool _isCompleted = false;

    // Constructor: creates the seven characteristics with their description and questions
    public Goal (string goalName) {
        _goalName = goalName;

        _specific = new Specific(
            "The more specific you are about your goals, the better and more able you’ll be to accomplish them no matter what method you use.",
            new List<string> {
                "How can you be more specific? ",
                "What more details can you give? "
            });

        _measurable = new Measurable(
            "Now it is time to evaluate how you will take action to measure it.",
            new List<string> {
                "How will you measure your goal? ",
                "How will you track your progress and know once you have achieved it? "
            });

        _achievable = new Achievable(
            "Considering how long it will take, potential obstacles, and measurement methods will all help you determine the realistic odds of achieving your set goal.",
            new List<string> {
                "Can you achieve the Goal? ",
                "What skills do you have? (Ex: determination, virtue) ",
                "What skills will you need to obtain? "
            });

        _relevant = new Relevant(
            "When a goal is relevant, it relates directly to a skill or professional development strategy that you want to improve.",
            new List<string> {
                "How important is the goal to you? ",
                "Is it relevant to your values and get you towards your purpose? "
            });

        _timebound = new Timebound(
            "Time-bound refers to the timeline you set for working toward your goals as well as how long it will take you to meet milestones and achieve your final results.",
            new List<string> {
                "When does this need to happen? ",
                "What is the end-date? ",
                "Why does it need to be timebound? "
            });

        _evaluate = new Evaluate(
            "This is where we move beyond goal characteristics and into goal interaction. Evaluation is about reviewing and reflecting.",
            new List<string> {
                "How did you perform? ",
                "What can you learn? "
            });

        _reward = new Reward(
            "Rewards help to build sustainable habits. ",
            new List<string> {
                "When and how will you celebrate? "
            });
    }

    // Behaviors

    public void CreateGoal() {
        _specific.CreateCharacteristic();
        Console.WriteLine("Okay \r\n");

        _measurable.CreateCharacteristic();
        Console.WriteLine("Next... \r\n");

        _achievable.CreateCharacteristic();
        Console.WriteLine("Now... \r\n");

        _relevant.CreateCharacteristic();
        Console.WriteLine("Now it's time... \r\n");

        _timebound.CreateCharacteristic();
        Console.WriteLine("Your goal was created! When you complete it, choose \"Report goal completed\" in the menu to evaluate and reward yourself. \r\n");
    }

    // Evaluate and Reward happen only after the person completes the goal
    public void CompleteGoal() {
        Console.WriteLine($"Congratulations on completing \"{_goalName}\"! Let's evaluate... \r\n");

        _evaluate.CreateCharacteristic();
        Console.WriteLine("Now let's celebrate! \r\n");

        _reward.CreateCharacteristic();
        _isCompleted = true;
        Console.WriteLine("Well done! Your goal is now a complete SMARTER goal. \r\n");
    }

    public string GetName() {
        return _goalName;
    }

    public bool IsCompleted() {
        return _isCompleted;
    }

    public void DisplayFinalGoal() {
        string status = _isCompleted ? "COMPLETED" : "IN PROGRESS";
        string notYet = "(report the goal as completed to fill this in)";

        Console.WriteLine($"\r\nYour goal is: {_goalName.ToUpper()} [{status}]\r\n");
        Console.WriteLine($"S -> {_specific.GetSummary()}");
        Console.WriteLine($"M -> {_measurable.GetSummary()}");
        Console.WriteLine($"A -> {_achievable.GetSummary()}");
        Console.WriteLine($"R -> {_relevant.GetSummary()}");
        Console.WriteLine($"T -> {_timebound.GetSummary()}");
        Console.WriteLine($"E -> {(_isCompleted ? _evaluate.GetSummary() : notYet)}");
        Console.WriteLine($"R -> {(_isCompleted ? _reward.GetSummary() : notYet)}");
        Console.WriteLine("");
        Console.WriteLine("----     S   M   A   R   T   E   R       G   O   A   L     ----");
        Console.WriteLine("");
    }
}
