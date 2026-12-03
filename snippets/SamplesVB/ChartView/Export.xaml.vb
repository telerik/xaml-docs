Imports System.IO
Imports System.Windows
Imports System.Windows.Media.Imaging

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class Export
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-export-block_2-vb
            Dim filename = "ExportedChart.png"
            Using fileStream As Stream = File.Open(filename, FileMode.OpenOrCreate)
                Telerik.Windows.Media.Imaging.ExportExtensions.ExportToImage(Me.chart, fileStream, New PngBitmapEncoder())
            End Using
            ' << radchartview-export-block_2-vb
        End Sub


    End Class
End Namespace
