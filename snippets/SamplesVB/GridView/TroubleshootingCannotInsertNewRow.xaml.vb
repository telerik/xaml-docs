Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingCannotInsertNewRow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private myCustomerID As String

        ' >> radgridview-troubleshooting-cannot-insert-new-row-solution-vb
        Private Sub ordersGrid_AddingNewDataItem(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs)
            e.NewObject = New Order() With {
                .CustomerID = myCustomerID
            }
        End Sub
        ' << radgridview-troubleshooting-cannot-insert-new-row-solution-vb
    End Class
End Namespace
