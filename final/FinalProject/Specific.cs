using System;

public class Specific : Characteristic {

    public Specific (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"S -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();
    }
}
