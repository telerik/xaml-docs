Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls.SyntaxEditor.Tagging.Taggers
Imports Telerik.Windows.SyntaxEditor.Core.Text

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-getting-started-block_3-vb
            Dim cSharptagger = New CSharpTagger(Me.syntaxEditor)
            Me.syntaxEditor.TaggersRegistry.RegisterTagger(cSharptagger)
            ' << radsyntaxeditor-getting-started-block_3-vb

            ' >> radsyntaxeditor-getting-started-block_2-vb
            Using reader As StreamReader = New StreamReader("../../CS_File.txt")
                Me.syntaxEditor.Document = New TextDocument(reader)
            End Using
            ' << radsyntaxeditor-getting-started-block_2-vb
        End Sub





    End Class
End Namespace
