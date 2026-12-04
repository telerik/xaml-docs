Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Legend

Namespace WpfApplication.SamplesCS.Legend
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radlegend-getting-started-defining_radlegend_in_code-vb
        Private Sub DefineLegendInCode()
            Dim legend As RadLegend = New RadLegend()
            legend.Items = New LegendItemCollection() From {
    New LegendItem() With {
        .Title = "Legend item 1",
        .MarkerFill = New SolidColorBrush(ColorConverter.ConvertFromString("#FF55AA33"))
    },
    New LegendItem() With {
        .Title = "Legend item 2",
        .MarkerFill = New SolidColorBrush(ColorConverter.ConvertFromString("#FFCC3399"))
    },
    New LegendItem() With {
        .Title = "Legend item 3",
        .MarkerFill = New SolidColorBrush(ColorConverter.ConvertFromString("#FF5511BB"))
    }
}
        End Sub
        ' << radlegend-getting-started-defining_radlegend_in_code-vb
    End Class
End Namespace
