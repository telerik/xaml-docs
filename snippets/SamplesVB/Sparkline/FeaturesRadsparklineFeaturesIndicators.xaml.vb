Imports System.Windows

Namespace WpfApplication.SamplesCS.Sparkline
    Public Partial Class FeaturesRadsparklineFeaturesIndicators
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsparkline-features-radsparkline-features-indicators-block_2-vb
            Me.sparklineControl.ShowMarkers = True
            ' << radsparkline-features-radsparkline-features-indicators-block_2-vb

            ' >> radsparkline-features-radsparkline-features-indicators-block_5-vb
            Me.sparklineControl.ShowHighPointIndicators = True
            ' << radsparkline-features-radsparkline-features-indicators-block_5-vb

            ' >> radsparkline-features-radsparkline-features-indicators-block_8-vb
            Me.sparklineControl.ShowLowPointIndicators = True
            ' << radsparkline-features-radsparkline-features-indicators-block_8-vb

            ' >> radsparkline-features-radsparkline-features-indicators-block_11-vb
            Me.sparklineControl.ShowNegativePointIndicators = True
            ' << radsparkline-features-radsparkline-features-indicators-block_11-vb

            ' >> radsparkline-features-radsparkline-features-indicators-block_14-vb
            Me.sparklineControl.ShowFirstPointIndicator = True
            ' << radsparkline-features-radsparkline-features-indicators-block_14-vb

            ' >> radsparkline-features-radsparkline-features-indicators-block_17-vb
            Me.sparklineControl.ShowLastPointIndicator = True
            ' << radsparkline-features-radsparkline-features-indicators-block_17-vb
        End Sub



    End Class
End Namespace
