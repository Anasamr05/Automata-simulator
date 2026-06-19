
public enum EdgeType
{
    Forward,    // from.column < to.column  → straight arrow
    Back,       // from.column > to.column  → curves below
    SameLevel,  // from.column == to.column → curves above
    SelfLoop,   // from == to               → loop on top
}