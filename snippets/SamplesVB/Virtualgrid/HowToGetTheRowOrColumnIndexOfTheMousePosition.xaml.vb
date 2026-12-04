Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports System.Linq
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class HowToGetTheRowOrColumnIndexOfTheMousePosition
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class MouseRightButtonDownExample1
            Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

            ' >> radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_1-vb
            Private Sub VirtualGrid_MouseRightButtonDown(sender As Object, e As MouseButtonEventArgs)
                Dim border = TryCast(e.OriginalSource, CanvasInputBorder)
                Dim columnIndex = VirtualGrid.GetColumnIndexAtMousePosition(border)
                Dim rowIndex = VirtualGrid.GetRowIndexAtMousePosition(border)
            End Sub
            ' << radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_1-vb
        End Class

        Private Class MouseRightButtonDownExample2
            Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

            ' >> radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_2-vb
            Private Sub VirtualGrid_MouseRightButtonDown(sender As Object, e As MouseButtonEventArgs)
                Dim border = TryCast(e.OriginalSource, CanvasInputBorder)
                If border Is Nothing Then
                    Dim element = TryCast(e.OriginalSource, FrameworkElement)
                    Dim panel = element.ParentOfType(Of VirtualizingCanvasBase)()
                    border = panel.ChildrenOfType(Of CanvasInputBorder)().FirstOrDefault()
                End If

                Dim columnIndex = VirtualGrid.GetColumnIndexAtMousePosition(border)
                Dim rowIndex = VirtualGrid.GetRowIndexAtMousePosition(border)
            End Sub
            ' << radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_2-vb
        End Class

    End Class
End Namespace
