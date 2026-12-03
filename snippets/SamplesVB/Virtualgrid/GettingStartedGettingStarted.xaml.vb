Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Private myCollection As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()

        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radvirtualgrid-getting-started-getting-started-block_3-vb
        Private Sub virtualGrid_CellValueNeeded(sender As Object, e As Telerik.Windows.Controls.VirtualGrid.CellValueEventArgs)
            e.Value = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex)
        End Sub
        ' << radvirtualgrid-getting-started-getting-started-block_3-vb

        Private Sub Block4()
            ' >> radvirtualgrid-getting-started-getting-started-block_4-vb
            Me.VirtualGrid.DataProvider = New Telerik.Windows.Controls.VirtualGrid.DataProvider(myCollection)
            ' << radvirtualgrid-getting-started-getting-started-block_4-vb
        End Sub

    End Class
End Namespace
