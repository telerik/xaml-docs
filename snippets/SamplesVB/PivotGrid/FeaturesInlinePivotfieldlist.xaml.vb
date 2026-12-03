Imports System.Windows
Imports Telerik.Windows.Controls.FieldList

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesInlinePivotfieldlist
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-inline-pivotfieldlist-block_2-vb
            FieldListBehavior.SetShowInline(Me.pivotGrid, True)
            ' << radpivotgrid-features-inline-pivotfieldlist-block_2-vb
        End Sub



    End Class
End Namespace
