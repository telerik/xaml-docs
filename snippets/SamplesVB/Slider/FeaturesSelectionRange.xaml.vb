Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Slider
    Public Partial Class FeaturesSelectionRange
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radslider-features-selection-range-block_4-vb
            Me.slider.Selection = New SelectionRange(Of Double)(0.2, 0.4)
            ' << radslider-features-selection-range-block_4-vb

            ' >> radslider-features-selection-range-block_7-vb
            Me.slider.MinimumRangeSpan = 5
            Me.slider.MaximumRangeSpan = 30
            ' << radslider-features-selection-range-block_7-vb

            ' >> radslider-features-selection-range-block_10-vb
            Me.slider.IsCoercionSuppressed = True
            ' << radslider-features-selection-range-block_10-vb
        End Sub



    End Class
End Namespace
