using System;  

public class RegexParser
{
    private string _input;
    private int _pos;

    private RegexParser(string input)
    {
        _input = input;
        _pos = 0;
    }

    public static RegexNode Parse(string input)
    {
        var parser = new RegexParser(input);
        return parser.ParseUnion();
    }

    private RegexNode ParseUnion()
    {
        RegexNode left = ParseConcat();

        while (_pos < _input.Length && _input[_pos] == '|')
        {
            _pos++;
            RegexNode right = ParseConcat();
            left = new RegexNode { Type = RegexNodeType.Union, Left = left, Right = right };
        }

        return left;
    }

    private RegexNode ParseConcat()
    {
        RegexNode left = ParseStar();

        while (_pos < _input.Length && _input[_pos] != ')' && _input[_pos] != '|')
        {
            RegexNode right = ParseStar();
            left = new RegexNode { Type = RegexNodeType.Concatenation, Left = left, Right = right };
        }

        return left;
    }

    private RegexNode ParseStar()
    {
        RegexNode node = ParseAtom();

        // important to loop to check for nested (*) or (+) or {n}
        while (_pos < _input.Length)
        {
            if (_input[_pos] == '*')// create a star node 
            {
                _pos++;
                node = new RegexNode { Type = RegexNodeType.KleeneStar, Left = node };
            }
            else if (_input[_pos] == '+')// same as the *
            {
                _pos++;
                node = new RegexNode { Type = RegexNodeType.Plus, Left = node };
            }
            else if (_input[_pos] == '{')
            {
                _pos++; // to jumb to the numver 
                string numStr = "";
                while (_pos < _input.Length && char.IsDigit(_input[_pos]))// take the number with all it's digits
                {
                    numStr += _input[_pos++];
                }
                
                if (_pos >= _input.Length || _input[_pos] != '}')
                    throw new InvalidOperationException("Missing closing '}' for repetition.");// no closing error
                _pos++; // consume '}'

                int n = int.Parse(numStr);

                if (n <= 0)
                    throw new InvalidOperationException("Repetition count must be at least 1.");// invalid number error

                // duplicate the term n times while linking them with concatenation nodes
                RegexNode expandedNode = node.Clone();
                for (int i = 1; i < n; i++)
                {
                    expandedNode = new RegexNode 
                    { 
                        Type = RegexNodeType.Concatenation, 
                        Left = expandedNode, 
                        Right = node.Clone() 
                    };
                }
                node = expandedNode;
            }
            else
            {
                break; // No more modifiers
            }
        }

        return node;
    }

    private RegexNode ParseAtom()
    {
        if (_pos < _input.Length && _input[_pos] == '(')// if there's a part with (). treat it as a separate regex and link it to the main tree
        {
            _pos++; // jump over '('
            RegexNode node = ParseUnion();
            if (_pos >= _input.Length || _input[_pos] != ')')
                throw new InvalidOperationException("Unmatched parentheses in the regex.");// no closing parenthesis
            _pos++; // jump over ')'
            return node;
        }

        char c = _input[_pos++];
        return new RegexNode { Type = RegexNodeType.Literal, Value = c };
    }
}