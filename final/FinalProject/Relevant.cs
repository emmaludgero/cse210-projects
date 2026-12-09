using System;

public class Relevant : Characteristic {

    private string _importance;

    public Relevant (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"R -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _importance = _answers[0];
    }
}
