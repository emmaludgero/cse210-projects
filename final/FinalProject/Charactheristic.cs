using System;

public abstract class Characteristic {

    // Attributes
    protected string _description;
    protected List<string> _questions = new List<string>();
    private List<string> _answers = new List<string>();

    // Constructor
    public Characteristic (string description, List<string> questions) {
        // TODO: save description and questions into the attributes
    }

    // Behaviors

    // Each child class (Specific, Measurable...) writes its own version of this
    public abstract void CreateCharacteristic();

    protected void AskQuestions() {
        // TODO: ask each question, read the answer, and add it to _answers
    }

    public string GetSummary() {
        // TODO: join the answers into one line, like "answer1; answer2;"
        return "";
    }
}