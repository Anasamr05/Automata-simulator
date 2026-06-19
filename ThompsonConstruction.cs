using System;

public static class ThompsonConstruction
{
    private static int _counter = 0;
    private static State NewState() => new State { Id = $"n{_counter++}" };

    public static Machine Build(RegexNode ast)
    {
        _counter = 0;
        var (start, accept) = BuildFrag(ast);
        
        // Explicitly set the flag on the final state using the unified bitwise flag
        accept.Type |= StateType.Accept; 
        
        UnityEngine.Debug.Log($"NFA Created. Start: {start.Id}, Accept: {accept.Id}");
        
        // Return a unified Machine, explicitly marked as an NFA
        return new Machine { StartState = start, IsDFA = false };
    }

    private static (State Start, State Accept) BuildFrag(RegexNode node)
    {
        switch (node.Type)// cretes a graph for each subtree then links them all using recursive
        {
            case RegexNodeType.Literal:
                var s = NewState(); var a = NewState();
                s.AddTransition(node.Value, a);
                return (s, a);
            
            case RegexNodeType.Concatenation:
                var left = BuildFrag(node.Left); var right = BuildFrag(node.Right);
                left.Accept.AddTransition(State.Epsilon, right.Start);
                return (left.Start, right.Accept);
            
            case RegexNodeType.Union:
                var uS = NewState(); var uA = NewState();
                var uL = BuildFrag(node.Left); var uR = BuildFrag(node.Right);
                uS.AddTransition(State.Epsilon, uL.Start);
                uS.AddTransition(State.Epsilon, uR.Start);
                uL.Accept.AddTransition(State.Epsilon, uA);
                uR.Accept.AddTransition(State.Epsilon, uA);
                return (uS, uA);
            
            case RegexNodeType.KleeneStar:
                var kS = NewState(); var kA = NewState();
                var kInner = BuildFrag(node.Left);
                kS.AddTransition(State.Epsilon, kInner.Start);
                kS.AddTransition(State.Epsilon, kA); // not enter at all
                kInner.Accept.AddTransition(State.Epsilon, kInner.Start); // Loop back
                kInner.Accept.AddTransition(State.Epsilon, kA);
                return (kS, kA);

            case RegexNodeType.Plus:
                var pS = NewState(); var pA = NewState();
                var pInner = BuildFrag(node.Left);
                pS.AddTransition(State.Epsilon, pInner.Start);
                pInner.Accept.AddTransition(State.Epsilon, pInner.Start); // Loop back
                pInner.Accept.AddTransition(State.Epsilon, pA);
                return (pS, pA);
                
            default: throw new Exception("Invalid AST Node");// invalid node type error
        }
    }
}