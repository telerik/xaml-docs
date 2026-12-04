Imports System.Windows

Namespace WpfApplication.SamplesCS.SvgImage
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsvgimage-getting-started-block_5-vb
            Me.svgImage.XmlSource = "<?xml version=""1.0"" encoding=""UTF-8"" standalone=""no""?>" & vbCrLf & "<svg height=""100"" width=""100"">" & vbCrLf & "  <circle cx=""50"" cy=""50"" r=""40"" stroke=""black"" stroke-width=""3"" fill=""red"" />" & vbCrLf & "</svg>"
            ' << radsvgimage-getting-started-block_5-vb
        End Sub



    End Class
End Namespace
