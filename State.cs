using System.Collections.Generic;

public class State 
{
    public const char Epsilon = '\0'; // how epsilon transitions is presented
    
    public string Id;  // state name 
    public StateType Type; // start/end/trap/normal
    public Dictionary<char, List<State>> Transitions = new(); // all transions from this state 

    public bool HasFlag(StateType flag) => (Type & flag) != 0; // instead of creating multiple bools, we can use bitwise flags for state types

  
    public void AddTransition(char symbol, State target) 
    {
        if (!Transitions.ContainsKey(symbol))
           { Transitions[symbol] = new List<State>();}
        Transitions[symbol].Add(target);
    }

    
    public State GetSingleTarget(char symbol) // for DFA there is only one destination per symbol
    {
        if (Transitions.TryGetValue(symbol, out var list) && list.Count > 0)
            return list[0]; 
        return null;
    }

}