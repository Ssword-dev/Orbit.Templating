## Add tokenizer contexts.

### Planned contexts:

- CSharpContext
   - CSharpLineCommentContext
   - CSharpMultilineCommentContext
   - CSharpStringContext
     - CSharpStringInterpolationExpressionContext
 - XmlContext
   - XmlTagOpenContext
     - XmlStringAttributeValueContext ("text-here")
     - XmlInterpolationAttributeValueContext (c# expr)
   - XmlChildrenContext (wrapper context)
     - XmlInterpolatationContext (c# expr)

## Tokenization Engine

Make a tokenization engine where we could build the tokenizer as multiple
modular components.