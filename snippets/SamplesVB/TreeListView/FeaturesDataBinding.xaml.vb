Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeListView
    Public Class WarehouseService
        Public Shared Function GetWarehouseData() As ObjectModel.ObservableCollection(Of Object)
            Return New ObjectModel.ObservableCollection(Of Object)()
        End Function

        Public Shared Function GetNames() As IEnumerable
            Return New String(-1) {}
        End Function
    End Class

    Public Partial Class FeaturesDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Wrapper()
            ' >> radtreelistview-features-data-binding-block_2-vb

            Me.radTreeListView.ItemsSource = WarehouseService.GetWarehouseData()
            ' << radtreelistview-features-data-binding-block_2-vb
        End Sub

    End Class
End Namespace
