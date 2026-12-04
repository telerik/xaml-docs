Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model.LineNumberings

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesLineNumbering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureLineNumbering()
            ' >> radrichtextbox-features-line-numbering-block_1-vb

            Dim numbering As LineNumbering = New LineNumbering(start:=10, distance:=20, countBy:=2, restart:=LineNumberingRestartType.Continuous)

            radRichTextBox.Document.Selection.SelectAll()
            radRichTextBox.ChangeSectionLineNumbering(numbering)
            ' << radrichtextbox-features-line-numbering-block_1-vb
        End Sub

    End Class
End Namespace
