Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.HeatMap
    Public Partial Class Labels
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainWindow
            Private heatMap As FrameworkElement = New FrameworkElement()
            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> radheatmap-labels-block_1-vb
        Public Class PlotInfo
            Public Property Row As String

            Public Property Column As String

            Public Property Value As Double
        End Class
        ' << radheatmap-labels-block_1-vb

        ' >> radheatmap-labels-block_2-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub New()
                InitializeComponent()

                Dim data = New List(Of PlotInfo)()

                For r = 0 To 20
                    For c = 0 To 20
                        Dim pi = New PlotInfo With {
    .Row = String.Format("Row {0}", r),
    .Column = String.Format("Col {0}", c),
    .Value = r + c
}
                        data.Add(pi)
                    Next
                Next

                heatMap.DataContext = data
            End Sub
        End Class
        ' << radheatmap-labels-block_2-vb
    End Class
End Namespace
