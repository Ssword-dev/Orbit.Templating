using Orbit.Templating.Tooling.Scanner;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orbit.Templating.Tooling.Tokenizer;

public class Tokenizer
{
    private IEnumerable<Lexeme> Lexemes { get; }

    public Tokenizer(IEnumerable<Lexeme> lexemes)
    {
        Lexemes = lexemes;
    }

    public IList<Token> Tokenize() {

    }
}