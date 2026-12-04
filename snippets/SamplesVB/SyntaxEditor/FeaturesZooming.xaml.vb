Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesZooming
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor = New RadSyntaxEditor()
        Public Sub New()
            Me.InitializeComponent()

            ' >> radsyntaxeditor-features-zooming-block_2-vb
            syntaxEditor.ZoomIn()
            syntaxEditor.ZoomOut()
            ' << radsyntaxeditor-features-zooming-block_2-vb

            ' >> radsyntaxeditor-features-zooming-block_3-vb

            syntaxEditor.ZoomTo(2)
            ' << radsyntaxeditor-features-zooming-block_3-vb
        End Sub



    End Class
End Namespace
