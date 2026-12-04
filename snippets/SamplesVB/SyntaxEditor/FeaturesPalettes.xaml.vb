Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls.SyntaxEditor.Palettes

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesPalettes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            Dim theme = "asd"
            ' >> radsyntaxeditor-features-palettes-block_1-vb

            Select Case theme
                Case "Crystal_Dark"
                    Me.syntaxEditor.Palette = SyntaxPalettes.Dark
                Case "Fluent_Dark"
                    Me.syntaxEditor.Palette = SyntaxPalettes.Dark
                Case "Green_Light"
                    Me.syntaxEditor.Palette = SyntaxPalettes.Neutral
                Case "Green_Dark"
                    Me.syntaxEditor.Palette = SyntaxPalettes.NeutralDark
                Case "VisualStudio2013_Dark"
                    Me.syntaxEditor.Palette = SyntaxPalettes.Dark
                Case "Expression_Dark"
                    Me.syntaxEditor.Palette = SyntaxPalettes.NeutralDark
                Case "Transparent"
                    Me.syntaxEditor.Palette = SyntaxPalettes.Neutral
                Case Else
                    Me.syntaxEditor.Palette = SyntaxPalettes.Light
            End Select
            ' << radsyntaxeditor-features-palettes-block_1-vb

            ' >> radsyntaxeditor-features-palettes-block_3-vb

            Dim customPalette = New SyntaxEditorPalette()
            customPalette.KeywordColor = CType(ColorConverter.ConvertFromString("#3232eb"), Color)
            customPalette.PreprocessorKeywordColor = CType(ColorConverter.ConvertFromString("#848484"), Color)
            customPalette.CommentColor = CType(ColorConverter.ConvertFromString("#006633"), Color)
            customPalette.IdentifierColor = CType(ColorConverter.ConvertFromString("#000000"), Color)
            customPalette.OperatorColor = CType(ColorConverter.ConvertFromString("#323232"), Color)
            customPalette.XmlAttributeColor = CType(ColorConverter.ConvertFromString("#cc2828"), Color)
            customPalette.XmlElementColor = CType(ColorConverter.ConvertFromString("#824910"), Color)
            customPalette.XmlCommentColor = CType(ColorConverter.ConvertFromString("#007b00"), Color)
            customPalette.XmlContentColor = CType(ColorConverter.ConvertFromString("#474747"), Color)
            customPalette.XmlStringColor = CType(ColorConverter.ConvertFromString("#0066cc"), Color)
            customPalette.XmlCharacterDataColor = CType(ColorConverter.ConvertFromString("#0066cc"), Color)
            customPalette.XmlTagColor = CType(ColorConverter.ConvertFromString("#7070ff"), Color)
            Me.syntaxEditor.Palette = customPalette
            ' << radsyntaxeditor-features-palettes-block_3-vb
        End Sub





    End Class
End Namespace
