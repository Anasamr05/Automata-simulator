using System.Collections.Generic;
using UnityEngine;  

public static class ConstraintChecker
{
    public static List<string> Validate(Machine machine, HashSet<char> alphabet)
    {
        var errors = new List<string>();

        // Get all reachable states starting from the machine's start state
        var allStates = GetAllStates(machine);  

        foreach (var state in allStates)
        {
            foreach (var symbol in alphabet)
            {
                // Check if the state is missing a transition for a character in the alphabet
                if (!state.Transitions.TryGetValue(symbol, out var targets) || targets.Count == 0)
                {
                    errors.Add($"State {state.Id} has no transition for symbol '{symbol}'.");
                }
                // Check if the state has multiple paths for the same symbol (Violates DFA rules)
                else if (targets.Count > 1)
                {
                    errors.Add($"State {state.Id} has {targets.Count} transitions for symbol '{symbol}' (Invalid DFA).");
                }
            }
        }

        return errors;
    }

    public static List<State> GetAllStates(Machine machine)
    {
        var allStates = new List<State>();
        var queue = new Queue<State>();
        var visited = new HashSet<State>();

        if (machine.StartState != null)
        {
            queue.Enqueue(machine.StartState); //
            visited.Add(machine.StartState); //
        }

        while (queue.Count > 0) //
        {
            State current = queue.Dequeue(); //
            allStates.Add(current); //

            // Iterate through every list of potential destination states for each symbol
            foreach (var targetList in current.Transitions.Values)
            {
                foreach (var next in targetList)
                {
                    if (visited.Add(next)) //
                    {
                        queue.Enqueue(next); //
                    }
                }
            }
        }

        return allStates;
    }
}