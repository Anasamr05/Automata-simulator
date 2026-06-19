public enum RegexNodeType// everything insige a regular expression
{
    Literal,
    Concatenation,
    Union,
    KleeneStar,
    Plus 
}

public class RegexNode
{
    public RegexNodeType Type;
    public char          Value;   // only for Literal
    public RegexNode     Left;
    public RegexNode     Right;   // only for Concatenation and Union

    // for n repition
    public RegexNode Clone()
    {
        return new RegexNode
        {
            Type = this.Type,
            Value = this.Value,
            Left = this.Left?.Clone(),
            Right = this.Right?.Clone()
        };
    }
}