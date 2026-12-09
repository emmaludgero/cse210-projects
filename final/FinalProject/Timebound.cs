using System;

public class Timebound : Characteristic {

    private string _periodOfTime;

    public Timebound (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"T -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _periodOfTime = _answers[1];
    }
}
