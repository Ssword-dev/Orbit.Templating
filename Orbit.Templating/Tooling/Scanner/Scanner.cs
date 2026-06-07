using System.Text;
using TextPosition = (int Line, int Column);

namespace Orbit.Templating.Tooling.Scanner;

/// <summary>
/// Scanner class responsible for tokenizing input text into lexemes, tracking line and column positions for accurate error reporting and further processing.
/// </summary>
/// <remarks>
/// <para>This scanner is designed to handle Unicode text properly, including emoji, surrogate pairs, and combining characters. It normalizes line endings to \n for consistent processing. The scanner yields lexemes of types: Whitespace, NewLine, Symbol, Text, and Number. Complex numbers are split into separate lexemes (e.g., "3.14" becomes "3", ".", "14"). The TextCursor class manages the scanning process and maintains accurate position tracking for each lexeme.</para>
/// <para><seealso cref="Rune">Rune Primitive (C# Reference)</seealso></para>
/// </remarks>
public sealed class Scanner
{
    public required IScannerOptions Options { get; init; }

    public Scanner(IScannerOptions? options = null)
    {
        Options = options ?? new DefaultScannerOptions();
    }

    /// <summary>
    /// Scans the input text and yields lexemes.
    /// </summary>
    /// <param name="input">The text to scan. Cannot be null.</param>
    /// <exception cref="ArgumentNullException">Thrown when input is null.</exception>
    public IEnumerable<Lexeme> Scan(string input)
    {
        if (input == null)
            throw new ArgumentNullException(nameof(input), "Input text cannot be null.");

        TextCursor cursor = new TextCursor(input);

        while (!cursor.IsAtEnd)
        {
            Rune current = cursor.Current;

            #region New Line Handling
            if (current == new Rune('\n'))
            {
                yield return new Lexeme
                {
                    Type = LexemeType.NewLine,
                    Value = "\n",
                    StartingLine = cursor.CurrentPosition.Line,
                    StartingColumn = cursor.CurrentPosition.Column,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column
                };

                cursor.MoveNext();
            }
            #endregion

            #region Whitespace Handling
            else if (Rune.IsWhiteSpace(current) && current != new Rune('\n'))
            {
                var builder = new StringBuilder();
                TextPosition start = cursor.CurrentPosition;

                while (!cursor.IsAtEnd && Rune.IsWhiteSpace(cursor.Current) && cursor.Current != new Rune('\n'))
                {
                    builder.Append(cursor.Current.ToString());
                    cursor.MoveNext();
                }

                yield return new Lexeme
                {
                    Type = LexemeType.Whitespace,
                    Value = builder.ToString(),
                    StartingLine = start.Line,
                    StartingColumn = start.Column,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column - 1
                };
            }
            #endregion

            #region Symbol Handling
            else if (Rune.IsSymbol(current) || Rune.IsPunctuation(current))
            {
                yield return new Lexeme
                {
                    Type = LexemeType.Symbol,
                    Value = current.ToString(),
                    StartingLine = cursor.CurrentPosition.Line,
                    StartingColumn = cursor.CurrentPosition.Column,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column
                };

                cursor.MoveNext();
            }
            #endregion

            #region Number Handling
            else if (Rune.IsDigit(current))
            {
                var builder = new StringBuilder();
                int startLine = cursor.CurrentPosition.Line;
                int startColumn = cursor.CurrentPosition.Column;

                while (!cursor.IsAtEnd && Rune.IsDigit(cursor.Current))
                {
                    builder.Append(cursor.Current.ToString());
                    cursor.MoveNext();
                }

                yield return new Lexeme
                {
                    Type = LexemeType.Number,
                    Value = builder.ToString(),
                    StartingLine = startLine,
                    StartingColumn = startColumn,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column - 1
                };
            }
            #endregion

            #region Text Handling
            else if (Rune.IsLetter(current) || current == new Rune('_'))
            {
                var builder = new StringBuilder();
                int startLine = cursor.CurrentPosition.Line;
                int startColumn = cursor.CurrentPosition.Column;

                while (!cursor.IsAtEnd && (Rune.IsLetterOrDigit(cursor.Current) || cursor.Current == new Rune('_')))
                {
                    builder.Append(cursor.Current.ToString());
                    cursor.MoveNext();
                }

                yield return new Lexeme
                {
                    Type = LexemeType.Text,
                    Value = builder.ToString(),
                    StartingLine = startLine,
                    StartingColumn = startColumn,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column - 1
                };
            }
            #endregion

            #region Fallback Handling
            else
            {
                // Treat unknown runes as symbols
                yield return new Lexeme
                {
                    Type = LexemeType.Symbol,
                    Value = current.ToString(),
                    StartingLine = cursor.CurrentPosition.Line,
                    StartingColumn = cursor.CurrentPosition.Column,
                    EndingLine = cursor.CurrentPosition.Line,
                    EndingColumn = cursor.CurrentPosition.Column
                };
                cursor.MoveNext();
            }
            #endregion
        }
    }
}
