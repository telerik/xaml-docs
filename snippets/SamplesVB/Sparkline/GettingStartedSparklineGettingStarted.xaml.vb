Imports System
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.Sparkline
    Public Partial Class GettingStartedSparklineGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsparkline-getting-started-sparkline-getting-started-block_3-vb
            Dim randomNumberGenerator = New Random()
            Dim source = New ObservableCollection(Of PlotInfo)()
            For i = 0 To 29
                source.Add(New PlotInfo() With {
                    .XValue = i,
                    .YValue = randomNumberGenerator.Next(100, 300)
                })
            Next
            Me.sparkline.ItemsSource = source
            ' << radsparkline-getting-started-sparkline-getting-started-block_3-vb
        End Sub

        ' >> radsparkline-getting-started-sparkline-getting-started-block_1-vb
        Public Class PlotInfo
            Public Property YValue As Double
            Public Property XValue As Double
        End Class
        ' << radsparkline-getting-started-sparkline-getting-started-block_1-vb



    End Class
End Namespace
