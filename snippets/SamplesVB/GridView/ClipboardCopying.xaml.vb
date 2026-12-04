Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ClipboardCopying
        Inherits Window
        Private radGridView As RadGridView
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-clipboard-copying-example_1_setting_the_clipboardcopymode_in_code-vb
            radGridView.ClipboardCopyMode = GridViewClipboardCopyMode.Cells Or GridViewClipboardCopyMode.Header
            ' << radgridview-clipboard-copying-example_1_setting_the_clipboardcopymode_in_code-vb
        End Sub



        ' >> radgridview-clipboard-copying-example_3_the_copyingcellclipboardcontent_event-vb
        Private Sub radGridView_CopyingCellClipboardContent(sender As Object, e As GridViewCellClipboardEventArgs)
            If Equals(e.Cell.Column.UniqueName, "FullName") Then
                Dim person = TryCast(e.Cell.Item, Person)
                e.Value = String.Format("{0} {1} {2}", person.FirstName, person.MiddleName, person.LastName)
            End If
        End Sub
        ' << radgridview-clipboard-copying-example_3_the_copyingcellclipboardcontent_event-vb

        Public Class Person
            Public Property FirstName As String
            Public Property MiddleName As String
            Public Property LastName As String
        End Class
    End Class
End Namespace
