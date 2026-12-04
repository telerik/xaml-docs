Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class FeaturesConversionApi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radTimeBar As RadTimeBar

        ' >> radtimebar-features-conversion-api-block_1-vb
        Private Sub UIElement_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
            Dim mousePosition = e.GetPosition(radTimeBar)
            Dim [date] = radTimeBar.ConvertPointToDateTime(mousePosition)
        End Sub
        ' << radtimebar-features-conversion-api-block_1-vb

    End Class
End Namespace
