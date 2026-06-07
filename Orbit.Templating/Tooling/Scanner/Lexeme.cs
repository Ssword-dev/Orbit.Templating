using TextPosition = (int Line, int Column);

namespace Orbit.Templating.Tooling.Scanner;

/// <summary>
/// Represents a lexical token (lexeme) produced by the Scanner.
/// </summary>
public sealed record Lexeme
{
    public required LexemeType Type { get; init; }
    public required string Value { get; init; }
    // Starting position of the lexeme in the input text (line and column).
    public required int StartingLine { get; init; }
    public required int StartingColumn { get; init; }
    public TextPosition StartingPosition => (StartingLine, StartingColumn);

    // Ending position of the lexeme in the input text (line and column).
    public required int EndingLine { get; init; }
    public required int EndingColumn { get; init; }
    public TextPosition EndingPosition => (EndingLine, EndingColumn);
}
