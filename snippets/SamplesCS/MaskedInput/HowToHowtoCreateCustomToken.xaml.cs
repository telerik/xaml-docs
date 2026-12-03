using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.MaskedInput
{
    // >> radmaskedinput-how-to-howto-create-custom-token-block_1-cs
    using System.Linq;
    using Telerik.Windows.Controls.MaskedInput.Tokens;

    public class CustomToken : ITokenValidationRule
    {
        public bool IsRequired
        {
            get { throw new NotImplementedException(); }
        }

        public bool IsValid(char ch)
        {
            throw new NotImplementedException();
        }

        public char Token
        {
            get { throw new NotImplementedException(); }
        }

        public TokenTypes Type
        {
            get { throw new NotImplementedException(); }
        }

        public string ValidChars
        {
            get { throw new NotImplementedException(); }
        }
    }
    // << radmaskedinput-how-to-howto-create-custom-token-block_1-cs

    public partial class HowToHowtoCreateCustomToken : Window
    {
        public HowToHowtoCreateCustomToken()
        {
            this.InitializeComponent();
        }

        private class Block2Container
        {
            // >> radmaskedinput-how-to-howto-create-custom-token-block_2-cs
            public class CustomToken : ITokenValidationRule
            {
                public bool IsRequired
                {
                    get { return false; }
                }
                public bool IsValid(char ch)
                {
                    throw new NotImplementedException();
                }
                public char Token
                {
                    get { return '$'; }
                }
                public TokenTypes Type
                {
                    get { return TokenTypes.AlphaNumeric; }
                }
                private string myValidChars = "0123456789#*";
                public string ValidChars
                {
                    get { return myValidChars; }
                }
            }
            // << radmaskedinput-how-to-howto-create-custom-token-block_2-cs
        }

        private string ValidChars = "0123456789#*";
        // >> radmaskedinput-how-to-howto-create-custom-token-block_3-cs
        public bool IsValid(char ch)
        {
            return ValidChars.Contains(ch);
        }
        // << radmaskedinput-how-to-howto-create-custom-token-block_3-cs

        private class Block4Container
        {
            // >> radmaskedinput-how-to-howto-create-custom-token-block_4-cs
            public class CustomToken : ITokenValidationRule
            {
                public bool IsRequired
                {
                    get { return false; }
                }
                public bool IsValid(char character)
                {
                    return ValidChars.Contains(character);
                }
                public char Token
                {
                    get { return '$'; }
                }
                public TokenTypes Type
                {
                    get { return TokenTypes.AlphaNumeric; }
                }
                private string myValidChars = "0123456789#*";
                public string ValidChars
                {
                    get { return myValidChars; }
                }
            }
            // << radmaskedinput-how-to-howto-create-custom-token-block_4-cs
        }

    }
}