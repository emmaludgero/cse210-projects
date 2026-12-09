using System;

public class Reward : Characteristic {

    private string _reward;

    public Reward (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"R -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _reward = _answers[0];
    }
}
