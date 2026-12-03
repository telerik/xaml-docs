Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-selection-block_2-vb

            Me.syntaxEditor.SelectionFill = New SolidColorBrush(Colors.Red)
            Me.syntaxEditor.SelectionFill.Opacity = 0.2
            Me.syntaxEditor.SelectionStroke = Brushes.DarkRed
            ' << radsyntaxeditor-features-selection-block_2-vb

            ' >> radsyntaxeditor-features-selection-block_4-vb

            Dim selectedText = Me.syntaxEditor.Selection.GetSelectedText()
            ' << radsyntaxeditor-features-selection-block_4-vb

            ' >> radsyntaxeditor-features-selection-block_6-vb

            Me.syntaxEditor.IsSelectionEnabled = False
            ' << radsyntaxeditor-features-selection-block_6-vb
        End Sub



    End Class
End Namespace
