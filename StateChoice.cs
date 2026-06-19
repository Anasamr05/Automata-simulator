using System.Collections.Generic;

public struct StateChoice
{
    public List<State> Path;   // The sequence of states (including epsilon jumps)
    public char Symbol;        // The character being processed
    public bool Consumes;      // Does this move consume a character from the input?

    // This makes the button text look clean in the Choice Window
    public override string ToString() 
    {
        string label = Symbol == '\0' ? "ε" : Symbol.ToString();
        return $"Move via {label} to {Path[Path.Count - 1].Id}";
    }
}