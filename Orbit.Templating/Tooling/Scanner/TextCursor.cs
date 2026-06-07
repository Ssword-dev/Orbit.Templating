using System.Globalization;
using System.Text;

namespace Orbit.Templating.Tooling.Scanner;

/// <summary>
/// Helper class to manage scanning of text input as a sequence of Runes (Unicode code points).
/// Tracks line and column positions for accurate lexeme position reporting.
/// Properly handles emoji, surrogate pairs, and combining characters.
/// Normalizes \r\n and standalone \r to \n on construction.
/// </summary>
public sealed class TextCursor
{
    private readonly string _normalizedText;
    private readonly List<(int Line, int Column, Rune Rune)> _runeCache;
    private int _runeIndex = 0;

    /// <summary>
    /// Creates a new TextCursor from the provided text.
    /// </summary>
    /// <param name="text">The text to scan. Cannot be null or empty.</param>
    /// <exception cref="ArgumentNullException">Thrown when text is null.</exception>
    public TextCursor(string text)
    {
        if (text == null)
            throw new ArgumentNullException(nameof(text), "Text cannot be null.");

        _normalizedText = NormalizeString(text);
        _runeCache = new List<(int, int, Rune)>();
        _cacheRunes();
    }

    public (int Line, int Column) CurrentPosition { get; private set; } = (1, 1);

    public bool IsAtEnd => _runeIndex >= _runeCache.Count;

    public Rune Current
    {
        get
        {
            if (IsAtEnd)
                throw new InvalidOperationException("Cannot read Current when at end of text.");
            return _runeCache[_runeIndex].Rune;
        }
    }

    /// <summary>
    /// Advances the cursor by one Rune, updating the current position.
    /// Returns false if already at or past the end.
    /// </summary>
    public bool MoveNext()
    {
        if (_runeIndex >= _runeCache.Count)
            return false;

        _runeIndex++;

        if (_runeIndex < _runeCache.Count)
        {
            var (line, column, _) = _runeCache[_runeIndex];
            CurrentPosition = (line, column);
        }

        return _runeIndex < _runeCache.Count;
    }

    /// <summary>
    /// Steps the cursor back by one Rune, updating the current position.
    /// Returns false if already at the start.
    /// </summary>
    public bool MovePrevious()
    {
        if (_runeIndex <= 0)
            return false;

        _runeIndex--;
        var (line, column, _) = _runeCache[_runeIndex];
        CurrentPosition = (line, column);
        return true;
    }

    /// <summary>
    /// Advances the cursor by <paramref name="count"/> Runes.
    /// Returns false if the skip would exceed the text length (cursor is clamped to end).
    /// </summary>
    public bool Skip(int count)
    {
        if (count <= 0)
            return true;

        int target = _runeIndex + count;

        if (target > _runeCache.Count)
        {
            _runeIndex = _runeCache.Count;
            return false;
        }

        // Walk Rune by Rune so CurrentPosition stays accurate.
        for (int i = 0; i < count; i++)
            MoveNext();

        return _runeIndex < _runeCache.Count;
    }

    /// <summary>
    /// Returns the Rune at <paramref name="offset"/> positions ahead without advancing the cursor.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the offset is out of range.</exception>
    public Rune Peek(int offset = 1)
    {
        int peekIndex = _runeIndex + offset;

        if (peekIndex < _runeCache.Count)
            return _runeCache[peekIndex].Rune;

        throw new InvalidOperationException($"Cannot peek {offset} Runes ahead; only {_runeCache.Count - _runeIndex} Runes remaining.");
    }

    /// <summary>
    /// Attempts to peek without throwing; returns false if the offset is out of range.
    /// </summary>
    public bool TryPeek(out Rune rune, int offset = 1)
    {
        int peekIndex = _runeIndex + offset;

        if (peekIndex < _runeCache.Count)
        {
            rune = _runeCache[peekIndex].Rune;
            return true;
        }

        rune = default;
        return false;
    }

    // -------------------------------------------------------------------------
    /// <summary>
    /// Pre-caches all Runes and their positions to avoid repeated position recalculation.
    /// </summary>
    private void _cacheRunes()
    {
        int line = 1;
        int column = 1;

        foreach (Rune rune in _normalizedText.EnumerateRunes())
        {
            _runeCache.Add((line, column, rune));

            if (rune == new Rune('\n'))
            {
                line++;
                column = 1;
            }
            else
            {
                column++;
            }
        }
    }

    private static string NormalizeString(string input) => NormalizeStringVariants(
        NormalizeLineEndings(input)
    );

    private static string NormalizeStringVariants(string input)
    {
        return input.Normalize(NormalizationForm.FormC);
    }

    private static string NormalizeLineEndings(string input)
        => input.Replace("\r\n", "\n").Replace("\r", "\n");
}
