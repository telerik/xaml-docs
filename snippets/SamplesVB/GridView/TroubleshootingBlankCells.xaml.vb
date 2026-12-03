Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingBlankCells
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-troubleshooting-blank-cells-example_4_setting_the_itemssource_of_gridviewcomboboxcolumn_programmatically-vb
        Private Sub gridView_DataLoaded(sender As Object, e As EventArgs)
            TryCast(Me.radGridView.Columns("Category"), GridViewComboBoxColumn).ItemsSource = GetCategories()
        End Sub
        ' << radgridview-troubleshooting-blank-cells-example_4_setting_the_itemssource_of_gridviewcomboboxcolumn_programmatically-vb

        Public Function GetCategories() As IEnumerable
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
