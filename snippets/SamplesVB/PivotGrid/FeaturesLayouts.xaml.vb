Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLayouts
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-layouts-block_2-vb
            Dim pivot As RadPivotGrid = New RadPivotGrid()
            pivot.HorizontalLayout = PivotLayoutType.Outline
            pivot.VerticalLayout = PivotLayoutType.Compact
            ' << radpivotgrid-features-layouts-block_2-vb
            Dim dataSourceProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
            ' >> radpivotgrid-features-layouts-block_4-vb
            dataSourceProvider.RowGroupDescriptions.Add(New Telerik.Pivot.Core.PropertyGroupDescription() With {
                .PropertyName = "Product"
            })
            dataSourceProvider.RowGroupDescriptions.Add(New DateTimeGroupDescription() With {
                .PropertyName = "Date",
                .[Step] = DateTimeStep.Month,
                .AutoShowSubTotals = False
            })
            ' << radpivotgrid-features-layouts-block_4-vb
        End Sub





    End Class
End Namespace
