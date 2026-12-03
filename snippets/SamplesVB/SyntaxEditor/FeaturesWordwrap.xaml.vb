Imports System.Windows

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesWordwrap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-wordwrap-block_2-vb
            Me.syntaxEditor.IsWordWrapEnabled = True
            ' << radsyntaxeditor-features-wordwrap-block_2-vb
        End Sub



    End Class
End Namespace
