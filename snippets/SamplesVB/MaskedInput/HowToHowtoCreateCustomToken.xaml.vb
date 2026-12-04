Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.MaskedInput.Tokens

Namespace WpfApplication.SamplesCS.MaskedInput

    Public Class CustomToken
        Implements ITokenValidationRule
        Public ReadOnly Property IsRequired As Boolean Implements ITokenValidationRule.IsRequired
            Get
                Throw New NotImplementedException()
            End Get
        End Property

        Public Function IsValid(ch As Char) As Boolean Implements ITokenValidationRule.IsValid
            Throw New NotImplementedException()
        End Function

        Public ReadOnly Property Token As Char Implements ITokenValidationRule.Token
            Get
                Throw New NotImplementedException()
            End Get
        End Property

        Public ReadOnly Property Type As TokenTypes Implements ITokenValidationRule.Type
            Get
                Throw New NotImplementedException()
            End Get
        End Property

        Public ReadOnly Property ValidChars As String Implements ITokenValidationRule.ValidChars
            Get
                Throw New NotImplementedException()
            End Get
        End Property
    End Class
    ' << radmaskedinput-how-to-howto-create-custom-token-block_1-vb

    Public Partial Class HowToHowtoCreateCustomToken
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Block2Container
            ' >> radmaskedinput-how-to-howto-create-custom-token-block_2-vb
            Public Class CustomToken
                Implements ITokenValidationRule
                Public ReadOnly Property IsRequired As Boolean Implements ITokenValidationRule.IsRequired
                    Get
                        Return False
                    End Get
                End Property
                Public Function IsValid(ch As Char) As Boolean Implements ITokenValidationRule.IsValid
                    Throw New NotImplementedException()
                End Function
                Public ReadOnly Property Token As Char Implements ITokenValidationRule.Token
                    Get
                        Return "$"c
                    End Get
                End Property
                Public ReadOnly Property Type As TokenTypes Implements ITokenValidationRule.Type
                    Get
                        Return TokenTypes.AlphaNumeric
                    End Get
                End Property
                Private myValidChars As String = "0123456789#*"
                Public ReadOnly Property ValidChars As String Implements ITokenValidationRule.ValidChars
                    Get
                        Return myValidChars
                    End Get
                End Property
            End Class
            ' << radmaskedinput-how-to-howto-create-custom-token-block_2-vb
        End Class

        Private ValidChars As String = "0123456789#*"
        ' >> radmaskedinput-how-to-howto-create-custom-token-block_3-vb
        Public Function IsValid(ch As Char) As Boolean
            Return ValidChars.Contains(ch)
        End Function
        ' << radmaskedinput-how-to-howto-create-custom-token-block_3-vb

        Private Class Block4Container
            ' >> radmaskedinput-how-to-howto-create-custom-token-block_4-vb
            Public Class CustomToken
                Implements ITokenValidationRule
                Public ReadOnly Property IsRequired As Boolean Implements ITokenValidationRule.IsRequired
                    Get
                        Return False
                    End Get
                End Property
                Public Function IsValid(character As Char) As Boolean Implements ITokenValidationRule.IsValid
                    Return ValidChars.Contains(character)
                End Function
                Public ReadOnly Property Token As Char Implements ITokenValidationRule.Token
                    Get
                        Return "$"c
                    End Get
                End Property
                Public ReadOnly Property Type As TokenTypes Implements ITokenValidationRule.Type
                    Get
                        Return TokenTypes.AlphaNumeric
                    End Get
                End Property
                Private myValidChars As String = "0123456789#*"
                Public ReadOnly Property ValidChars As String Implements ITokenValidationRule.ValidChars
                    Get
                        Return myValidChars
                    End Get
                End Property
            End Class
            ' << radmaskedinput-how-to-howto-create-custom-token-block_4-vb
        End Class

    End Class
End Namespace
