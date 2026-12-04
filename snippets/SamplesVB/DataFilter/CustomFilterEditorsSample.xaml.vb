Imports Telerik.Windows.Controls
Imports System.Windows.Controls
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.Data.DataFilter

Namespace WpfApplication.SamplesCS.DataFilter
    ' >> raddatafilter-how-to-create-custom-filter-editors-block_4-vb
    Public Partial Class CustomFilterEditorsSample
        Inherits UserControl
        Public Sub New()
            Me.InitializeComponent()
            Me.radDataFilter.Source = GetEmployees()
        End Sub
        Private Sub radDataFilter_EditorCreated(sender As Object, e As EditorCreatedEventArgs)
            Select Case e.ItemPropertyDefinition.PropertyName
                Case "Title"
                    CType(e.Editor, RadComboBox).ItemsSource = GetTitles()
            End Select
        End Sub
        Public Function GetTitles() As List(Of String)
            Return New List(Of String)() From {
                "Owner",
                "Sales Representative",
                "Sales Associate",
                "Sales Agent",
                "Marketing Assistent"
            }
        End Function
    End Class
    ' << raddatafilter-how-to-create-custom-filter-editors-block_4-vb
End Namespace
