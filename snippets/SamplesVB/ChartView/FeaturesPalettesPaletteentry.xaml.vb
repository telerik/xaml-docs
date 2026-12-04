Imports System.Windows
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesPalettesPaletteentry
        Inherits Window
        Private series As BarSeries
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-features-palettes-paletteentry-example_2_getting_the_palette_entry_of_a_series-vb
            Dim index As Integer = Me.chart.Series.IndexOf(series)
            Dim paletteEntry As PaletteEntry? = Me.chart.Palette.GetEntry(series, index)
            ' << radchartview-features-palettes-paletteentry-example_2_getting_the_palette_entry_of_a_series-vb
        End Sub


    End Class
End Namespace
