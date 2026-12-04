Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesColumnAndRowResizing
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-column-and-row-resizing-block_1-vb
        Private Sub VirtualGrid_Loaded(sender As Object, e As RoutedEventArgs)
            VirtualGrid.FitColumnWidthToContent(1)
        End Sub
        ' << radvirtualgrid-features-column-and-row-resizing-block_1-vb

    End Class
End Namespace
