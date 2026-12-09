using System;

public class Evaluate : Characteristic {

    private List<string> _achievements = new List<string>();

    public Evaluate (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"E -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _achievements.Add(_answers[0]);
    }
}
