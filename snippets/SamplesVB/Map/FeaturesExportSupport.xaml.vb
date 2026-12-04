Imports System.IO
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesExportSupport
        Inherits Window
        Private radMap As RadMap
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-export-support-block_1-vb
            radMap.ExportToImage("../../map-image.png")
            ' << radmap-features-export-support-block_1-vb

            ' >> radmap-features-export-support-block_2-vb
            Using stream = File.Create("../../map-image.png")
                radMap.ExportToImage(stream)
            End Using
            ' << radmap-features-export-support-block_2-vb

            ' >> radmap-features-export-support-block_3-vb
            radMap.ExportToImage("../../map-image.png", includeMapObjects:=True)
            ' << radmap-features-export-support-block_3-vb

            ' >> radmap-features-export-support-block_4-vb
            radMap.ExportToImage("../../map-image.png", encoder:=New PngBitmapEncoder())
            ' << radmap-features-export-support-block_4-vb
        End Sub



    End Class
End Namespace
