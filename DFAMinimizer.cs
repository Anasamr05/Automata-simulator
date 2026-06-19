using System.Collections.Generic;
using System.Linq;

public static class DFAMinimizer
{
    public static Machine Minimize(Machine dfa, HashSet<char> alphabet)
    {
        // 1. Initial Partition: Group by Accept vs Non-Accept
        var states = GetAllStates(dfa.StartState).Where(s => s.Type != StateType.Trap).ToList();
        var partitions = new List<HashSet<State>>();
        
        var acceptStates = new HashSet<State>(states.Where(s => s.HasFlag(StateType.Accept)));
        var nonAcceptStates = new HashSet<State>(states.Where(s => !s.HasFlag(StateType.Accept)));

        if (acceptStates.Count > 0) partitions.Add(acceptStates);
        if (nonAcceptStates.Count > 0) partitions.Add(nonAcceptStates);

        
        bool changed = true;// for the first partition
        while (changed)
        {
            changed = false;//this is the last loop unless change is made
            var newPartitions = new List<HashSet<State>>();// the updated partitions . not only the new ones

            foreach (var partition in partitions)
            {
                if (partition.Count <= 1)// if the group have only 1 state just add it as it is
                {
                    newPartitions.Add(partition);
                    continue;
                }

                // Group states in this partition by their transition targets
                var groups = partition.GroupBy(s => GetTransitionSignature(s, alphabet, partitions));// returns a dictionary where the key is signiture and the value is a list of states with that signature. signature is a string that represents the transitions of the state to other partitions. states with the same signature are in the same group

                if (groups.Count() > 1)// at least 1 split happend
                {
                    changed = true;
                    foreach (var group in groups) newPartitions.Add(new HashSet<State>(group));// add all new partitions to the new partitions list
                }
                else
                {
                    newPartitions.Add(partition);// if no change add the original partition 
                }
            }
            partitions = newPartitions;// new partitions is now the current
        }

        // 3. Reconstruct the Machine from Partitions
        return Reconstruct(dfa, partitions, alphabet);
    }

    private static List<State> GetAllStates(State start)
    {
        var visited = new HashSet<State>();
        var stack = new Stack<State>();
        stack.Push(start);
        while (stack.Count > 0)
        {
            var s = stack.Pop();
            if (visited.Add(s))
            {
                
                foreach (var targetList in s.Transitions.Values) 
                {
                    foreach (var t in targetList) stack.Push(t);
                }
            }
        }
        return visited.ToList();
    }

    private static Machine Reconstruct(Machine oldDfa, List<HashSet<State>> partitions, HashSet<char> alphabet)
    {
        var machine = new Machine { trapState = oldDfa.trapState };// bring bach the trap state execluded earlier
        var stateMap = new Dictionary<HashSet<State>, State>();
        
        
        int stateCounter = 0; //for simplified naming

        // Create new States for each partition
        foreach (var p in partitions)
        {
            var representative = p.First();
            var newState = new State
            {
               
                Id = "S" + stateCounter++, 
                Type = representative.Type // Preserves Start, Accept, etc.
            };
            stateMap[p] = newState;
            if (p.Contains(oldDfa.StartState)) machine.StartState = newState;
        }

        // Link Transitions
        foreach (var p in partitions)
        {
            var newState = stateMap[p];
            var oldState = p.First();
            foreach (var c in alphabet)
            {
                // FIX: Retrieve from list and wrap new targets in Lists
                if (oldState.Transitions.TryGetValue(c, out var targets) && targets.Count > 0)
                {
                    var target = targets[0]; // DFA single target
                    if (target.Type == StateType.Trap)
                        newState.Transitions[c] = new List<State> { machine.trapState };
                    else
                        newState.Transitions[c] = new List<State> { stateMap[partitions.First(part => part.Contains(target))] };
                }
            }
        }
        return machine;
    }

      private static object GetTransitionSignature(State s, HashSet<char> alphabet, List<HashSet<State>> partitions)
    {
        return string.Join("|", alphabet.OrderBy(c => c).Select(c => {
            var target = s.GetSingleTarget(c); 
            if (target == null) return "-1"; // Handle missing transitions gracefully
            return partitions.FindIndex(p => p.Contains(target)).ToString();
        }));
    }
}