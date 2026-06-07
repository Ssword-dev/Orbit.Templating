namespace Orbit.Templating.Tooling.Tokenizer;

public abstract record Token
{
    public string Type { get; }
    public string Value { get; }
    public (int Line, int Column) Start { get; }
    public (int Line, int Column) End { get; }

    public Token(
        string type,
        string value,
        (int Line, int Column) start,
        (int Line, int Column) end
    )
    {
        Type = type;
        Value = value;
        Start = start;
        End = end;
    }
}
