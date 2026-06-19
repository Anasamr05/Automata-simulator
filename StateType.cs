using System;
using System.Collections.Generic;

[Flags]

public enum StateType
{
    Normal = 0,
    Start = 1,
    Accept = 2,
    Trap = 4
}