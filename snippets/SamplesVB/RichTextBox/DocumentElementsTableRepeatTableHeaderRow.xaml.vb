Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class DocumentElementsTableRepeatTableHeaderRow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub RepeatHeaderRows()
            ' >> radrichtextbox-document-elements-table-repeat-table-header-row-block_2-vb
            Dim row As TableRow = New TableRow()
            row.RepeatOnEveryPage = True
            ' << radrichtextbox-document-elements-table-repeat-table-header-row-block_2-vb

            ' >> radrichtextbox-document-elements-table-repeat-table-header-row-block_4-vb
            Dim firstRow As TableRow = radRichTextBox.Document.EnumerateChildrenOfType(Of TableRow)().First()
            radRichTextBox.ChangeTableRowRepeatOnEveryPage(firstRow)
            ' << radrichtextbox-document-elements-table-repeat-table-header-row-block_4-vb
        End Sub

    End Class
End Namespace
