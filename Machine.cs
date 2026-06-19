using System.Collections.Generic;
using System.Linq;

public class Machine
{
    public State StartState;
    public State trapState; 
    public bool IsDFA; // to know automata type

    public Machine()
    {
        trapState = new State { Id = "TrapState", Type = StateType.Trap };
    }

  
}