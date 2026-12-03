Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesScrolling
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> radvirtualgrid-features-scrolling-block_1-vb
            VirtualGrid.ScrollIndexIntoViewAsync(40, 20, New Action(Sub() MessageBox.Show("Finished!")), New Action(Sub() MessageBox.Show("Failed!")))
            ' << radvirtualgrid-features-scrolling-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> radvirtualgrid-features-scrolling-block_2-vb
            VirtualGrid.ScrollRowIndexIntoViewAsync(40, New Action(Sub() MessageBox.Show("Finished!")), New Action(Sub() MessageBox.Show("Failed!")))
            ' << radvirtualgrid-features-scrolling-block_2-vb
        End Sub

        Private Sub Block3()
            ' >> radvirtualgrid-features-scrolling-block_3-vb
            VirtualGrid.ScrollColumnIndexIntoViewAsync(40, New Action(Sub() MessageBox.Show("Finished!")), New Action(Sub() MessageBox.Show("Failed!")))
            ' << radvirtualgrid-features-scrolling-block_3-vb
        End Sub

    End Class
End Namespace
