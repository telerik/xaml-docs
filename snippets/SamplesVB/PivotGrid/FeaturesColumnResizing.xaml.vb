Imports System.Windows

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesColumnResizing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-column-resizing-block_2-vb
            Me.pivotGrid.CanUserResizeColumns = True
            ' << radpivotgrid-features-column-resizing-block_2-vb

            ' >> radpivotgrid-features-column-resizing-block_4-vb
            Me.pivotGrid.MinimumResizeWidth = 50
            Me.pivotGrid.MaximumResizeWidth = 150
            ' << radpivotgrid-features-column-resizing-block_4-vb
        End Sub



    End Class
End Namespace
