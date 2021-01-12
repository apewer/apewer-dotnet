using System;
using System.Collections.Generic;
using System.Text;

namespace MarkdownSharp
{

    internal enum TokenType
    {
        Text, 
        Tag
    }

    internal struct Token
    {

        public Token(TokenType type, string value)
        {
            Type = type;
            Value = value;
        }

        public TokenType Type;
        public string Value;

    }

}
