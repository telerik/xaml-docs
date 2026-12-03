Imports System.Windows
Imports Telerik.Windows.Controls
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesConversion
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radCartesianChart1 As RadCartesianChart

        ' >> radchartview-features-conversion-block_1-vb
        Private Sub UIElement_MouseMove(sender As Object, e As MouseEventArgs)
            Dim mousePosition = e.GetPosition(radCartesianChart1)
            Dim tuple = radCartesianChart1.ConvertPointToData(mousePosition)

            Dim Category = CStr(tuple.FirstValue)
            Dim Value As Double = tuple.SecondValue
            '...
        End Sub
        ' << radchartview-features-conversion-block_1-vb
    End Class
End Namespace
