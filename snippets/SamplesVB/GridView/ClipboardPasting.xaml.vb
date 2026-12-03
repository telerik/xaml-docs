Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ClipboardPasting
        Inherits Window
        Public Class Company
            Public Property Name As String
        End Class

        Public Class EFContext
            Public Property Companies As List(Of Company)
        End Class

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-clipboard-pasting-example_1_utilizing_pasting_and_pastingcellclipboardcontent_events-vb
        Private Sub radGridView1_Pasting(sender As Object, e As GridViewClipboardEventArgs)
            e.Cancel = True
        End Sub

        Private context As EFContext = New EFContext()

        Private Sub radGridView1_PastingCellClipboardContent(sender As Object, e As GridViewCellClipboardEventArgs)
            If Equals(e.Cell.Column.UniqueName, "Company") Then
                Dim companyName = e.Value.ToString()
                Dim company = context.Companies.Where(Function(c) Equals(c.Name, companyName)).FirstOrDefault()
                If company IsNot Nothing Then
                    e.Value = company
                Else
                    e.Cancel = True
                End If
            End If
        End Sub
        ' << radgridview-clipboard-pasting-example_1_utilizing_pasting_and_pastingcellclipboardcontent_events-vb
    End Class
End Namespace
