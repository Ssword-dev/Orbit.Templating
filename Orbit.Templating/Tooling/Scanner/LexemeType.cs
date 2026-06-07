namespace Orbit.Templating.Tooling.Scanner;

/// <summary>
/// Enumeration of lexeme types produced by the scanner.
/// </summary>
public enum LexemeType
{
    /// <summary>
    /// Represents a sequence of horizontal whitespace characters (spaces, tabs) in the input text.
    /// </summary>
    Whitespace,

    /// <summary>
    /// Represents a new line in the input text.
    /// </summary>
    NewLine,

    /// <summary>
    /// Represents a single punctuation mark, operator, or special character (e.g., &lt;, &gt;, =, {, }).
    /// </summary>
    Symbol,

    /// <summary>
    /// Represents a word, identifier, or alphabetic sequence.
    /// </summary>
    Text,

    /// <summary>
    /// Represents a raw sequence of digits (e.g., "123"). 
    /// Note: Complex numbers like "3.14" or "1e10" are split by the scanner into separate chunks.
    /// </summary>
    Number
}
