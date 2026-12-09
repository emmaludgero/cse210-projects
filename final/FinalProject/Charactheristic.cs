using System;

public abstract class Characteristic {

    // Attributes
    protected string _description;
    protected List<string> _questions = new List<string>();
    protected List<string> _answers = new List<string>();

    // Constructor
    public Characteristic (string description, List<string> questions) {
        _description = description;
        _questions = questions;
    }

    // Behaviors

    // Each child class (Specific, Measurable...) writes its own version of this
    public abstract void CreateCharacteristic();

    protected void AskQuestions() {
        foreach (string question in _questions)
        {
            Console.Write(question);
            string answer = Console.ReadLine();
            _answers.Add(answer);
            Console.WriteLine(" ");
        }
    }

    public string GetSummary() {
        string summary = "";
        foreach (string answer in _answers)
        {
            summary += $"{answer}; ";
        }
        return summary;
    }
}
