using System;

public class Menu {

    // Attributes
    private List<Goal> _goals = new List<Goal>();

    // Constructor
    public Menu () {
        // TODO: set up anything the menu needs when it starts (can stay empty)
    }

    // Behaviors

    public void Run() {
        // TODO: show the welcome, then keep showing the options until the user picks Quit
    }

    private void DisplayWelcome() {
        // TODO: print the welcome message and explain what SMARTER goals are
    }

    private void DisplayOptions() {
        // TODO: print the options: 1. Create a new goal, 2. Display my goals, 3. Quit
    }

    private void CreateNewGoal() {
        // TODO: ask for the goal name, create a Goal, call CreateGoal(), and add it to _goals
    }

    private void DisplayGoals() {
        // TODO: call DisplayFinalGoal() on each goal in _goals
    }
}