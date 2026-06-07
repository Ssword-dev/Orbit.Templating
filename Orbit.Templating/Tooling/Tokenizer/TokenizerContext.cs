namespace Orbit.Templating.Tooling.Tokenizer;

/// <summary>
/// A context in the tokenizer.
/// </summary>
/// <remarks>
/// A context in the tokenizer controls what rules apply,
/// contexts are stored in the context stack,
/// and should be popped later by certain conditions in rules,
/// if at the end of EOL, the tokenizer context stack is not empty,
/// then the code is incomplete, when this happens, we may throw an error
/// or proceed with partial parsing.
/// </remarks>
public abstract class TokenizerContext
{
}

// TODO: Add tokenizer contexts here.
// Planned contexts:
// - CSharpContext
//   - CSharpLineCommentContext
//   - CSharpMultilineCommentContext
//   - CSharpStringContext
//     - CSharpStringInterpolationExpressionContext
// - XmlContext
//   - XmlTagOpenContext
//     - XmlStringAttributeValueContext ("text-here")
//     - XmlInterpolationAttributeValueContext (c# expr)
//   - XmlChildrenContext (wrapper context)
//     - XmlInterpolatationContext (c# expr)