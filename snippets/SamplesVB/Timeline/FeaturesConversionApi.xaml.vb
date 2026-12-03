Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesConversionApi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radTimeline As RadTimeline

        ' >> radtimeline-features-conversion-api-block_1-vb
        Private Sub UIElement_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
            Dim mousePosition = e.GetPosition(radTimeline)
            Dim [date] = radTimeline.ConvertPointToDateTime(mousePosition)
        End Sub
        ' << radtimeline-features-conversion-api-block_1-vb

    End Class
End Namespace
