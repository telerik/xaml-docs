Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Partial Class StylesAndTemplatesStylingRadspellchecker
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radspellchecker-styles-and-templates-styling-radspellchecker-block_1-vb
            RadSpellChecker.WindowSettings.Theme = New SummerTheme()
            ' << radspellchecker-styles-and-templates-styling-radspellchecker-block_1-vb
        End Sub

    End Class
End Namespace
