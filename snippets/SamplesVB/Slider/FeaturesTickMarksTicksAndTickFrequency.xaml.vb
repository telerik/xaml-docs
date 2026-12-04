Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Slider
    Public Partial Class FeaturesTickMarksTicksAndTickFrequency
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radslider-features-tick-marks-ticks-and-tick-frequency-block_3-vb
            Dim radSlider1 As RadSlider = New RadSlider()
            radSlider1.Maximum = 10
            Dim tickCollection As DoubleCollection = New DoubleCollection()
            tickCollection.Add(3)
            tickCollection.Add(5)
            tickCollection.Add(7)
            radSlider1.Ticks = tickCollection
            radSlider1.TickPlacement = TickPlacement.TopLeft
            Me.LayoutRoot.Children.Add(radSlider1)
            ' << radslider-features-tick-marks-ticks-and-tick-frequency-block_3-vb
        End Sub



    End Class
End Namespace
