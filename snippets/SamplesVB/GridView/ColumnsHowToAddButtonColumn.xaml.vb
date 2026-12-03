Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToAddButtonColumn
        Inherits Window
        Private clubsGrid As RadGridView
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-columns-how-to-add-button-column-define_the_custom_column_in_code_behind-vb
        Private Sub clubsGrid_DataLoaded(sender As Object, e As EventArgs)
            clubsGrid.Columns.Add(New MyButtonColumn() With {
    .Header = "Delete"
})
        End Sub
        ' << radgridview-columns-how-to-add-button-column-define_the_custom_column_in_code_behind-vb
    End Class

    ' >> radgridview-columns-how-to-add-button-column-override_the_createcellelement_method-vb
    Public Class MyButtonColumn
        Inherits GridViewColumn
        Public Overrides Function CreateCellElement(cell As GridViewCell, dataItem As Object) As FrameworkElement
            Dim button As RadButton = TryCast(cell.Content, RadButton)

            If button Is Nothing Then
                button = New RadButton()
                button.Content = "Delete"
                button.Command = RadGridViewCommands.Delete
                button.CommandParameter = dataItem
            End If

            Return button
        End Function
    End Class
    ' << radgridview-columns-how-to-add-button-column-override_the_createcellelement_method-vb
End Namespace
