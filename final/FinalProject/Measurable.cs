using System;

public class Measurable : Characteristic {

    private string _measure;

    public Measurable (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"M -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _measure = _answers[0];
    }
}
