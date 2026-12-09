using System;

public class Achievable : Characteristic {

    private List<string> _skills = new List<string>();
    private List<string> _futureSkills = new List<string>();

    public Achievable (string description, List<string> questions) : base (description, questions) {}

    public override void CreateCharacteristic()
    {
        Console.WriteLine($"A -> {_description}");
        Console.WriteLine("\r\n");
        AskQuestions();

        // Keep the key answer in this class's own field
        _skills = SplitList(_answers[1]);
        _futureSkills = SplitList(_answers[2]);
    }

    // Turns "determination, virtue" into a list: ["determination", "virtue"]
    private List<string> SplitList(string text)
    {
        List<string> items = new List<string>();
        foreach (string item in text.Split(','))
        {
            if (item.Trim() != "")
            {
                items.Add(item.Trim());
            }
        }
        return items;
    }
}
