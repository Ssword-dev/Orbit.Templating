using System;
using System.Collections.Generic;
using System.Text;

namespace Orbit.Templating.Tooling.Tokenizer;

public enum TokenType
{
    #region CSXML (CSX)
    XmlTagOpenStart, // <div
    XmlAttributeName, // Id or Class
    XmlAttributeAssignment, // =
    XmlAttributeStringLiteralValue, // "text-here"
    XmlAttributeInterpolationValue, // {<c# expr>}
    XmlTagOpenSelfClose,
    XmlTagOpenEnd, // >
    XmlText, // text-here
    XmlInterpolationChild, // {<c# expr>}
    XmlTagClose, // </div>
    #endregion

    #region Comments
    LineCommentStart, // //
    LineCommentContent, // (text)
    BlockCommentStart, // /*
    BlockCommentContent, // (text)
    BlockCommentEnd, // */
    #endregion

    #region XML Doc
    XmlDocTagOpenStart,
    XmlDocAttributeName,
    XmlDocAttributeAssignment,
    XmlDocAttributeValue, // "<text-here>"
    XmlDocTagOpenEnd,
    XmlDocTagSelfClose,
    XmlDocText,
    XmlDocTagClose,
    #endregion

    #region C#
    BlockOpen,  // {
    BlockClose, // }
    ParenOpen,  // (
    ParenClose, // )
    Comma,      // ,
    Semicolon,  // ;

    // Types
    TypeIdentifier, // an identifier that references a type.

    // Type Generics
    GenericOpen,
    GenericClose,
    
    // things like new may have initializer blocks.
    // i am going to treat them specially here.
    InitializerOpen,
    InitializerClose,

    // Boolean
    BooleanLiteral,

    // Numbers
    NumericLiteral,
    NumericLiteralSuffix, // f, m, ...

    // Characters
    CharacterLiteral,

    // String
    InterpolationStringPrefix,
    VerbatimStringPrefix,

    StringLiteralStart,     // "
    StringLiteralContent,   // <text-here>
    StringLiteralEnd,       // "

    LiteralStringLiteralStart,      // """
    LiteralStringLiteralContent,    // <text-here>
    LiteralStringLiteralEnd,

    UnaryOperator, // <op><expr>
    BinaryOperator, // <expr><op><expr>

    Identifier,     // an identifier that references a variable.
    Keyword,

    // Preprocessor
    // this is a loose definition of preprocessor directives.
    // one day, if we support plugins for templating tooling,
    //  the user will be allowed to define their own preprocessor
    // directives, by intercepting these kinds of nodes in the
    // AST and transmutating them into other kinds of code.
    PreprocessorDirective,
    PreprocessorDirectiveParameters
    #endregion
}