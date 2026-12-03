Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
Imports System.Windows

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class FeaturesPalettes
        Inherits Window
        Private chart As RadCartesianChart3D
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-features-palettes-example_2_setting_a_palette_in_code-vb
            chart.Palette = Chart3DPalettes.Windows8
            ' << radchartview3d-features-palettes-example_2_setting_a_palette_in_code-vb
        End Sub


    End Class
End Namespace
