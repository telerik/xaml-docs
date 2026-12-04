Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.IO
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesImageExport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            Dim stream As Stream = New FileStream("c:\temp\xDiagram.png", FileMode.Create)
            ' >> raddiagram-features-image-export-block_7-vb
            Me.xDiagram.ExportToImage(stream, backgroundBrush:=New SolidColorBrush(Colors.BlanchedAlmond), margin:=New Thickness(20))
            ' << raddiagram-features-image-export-block_7-vb

            ' >> raddiagram-features-image-export-block_9-vb
            'export to BMP
            Me.xDiagram.Export("bmp")
            'export to PNG
            'xDiagram.Export("png");
            ' << raddiagram-features-image-export-block_9-vb

            ' >> raddiagram-features-image-export-block_11-vb
            Diagrams.DiagramCommands.Export.Execute("bmp", Nothing)
            ' << raddiagram-features-image-export-block_11-vb
        End Sub

        ' >> raddiagram-features-image-export-block_3-vb
        Private Sub ExportToImage(sender As Object, e As RoutedEventArgs)
            Using stream = File.Open("c:\temp\xDiagram.png", FileMode.Create)
                Me.xDiagram.ExportToImage(stream)
            End Using
        End Sub
        ' << raddiagram-features-image-export-block_3-vb

        ' >> raddiagram-features-image-export-block_4-vb
        Private Sub ExportToImage2(sender As Object, e As RoutedEventArgs)
            Using stream = File.Open("c:\temp\xDiagram.png", FileMode.Create)
                Me.xDiagram.ExportToImage(stream, Nothing, New Rect(10, 10, 150, 150), New Size(200, 600))
            End Using
        End Sub
        ' << raddiagram-features-image-export-block_4-vb

        ' >> raddiagram-features-image-export-block_5-vb
        Private Sub ExportToImage3(sender As Object, e As RoutedEventArgs)
            Using stream = File.Open("c:\temp\xDiagram.png", FileMode.Create)
                Me.xDiagram.ExportToImage(stream, Nothing, New Rect(10, 10, 150, 150))
            End Using
        End Sub
        ' << raddiagram-features-image-export-block_5-vb

        ' >> raddiagram-features-image-export-block_6-vb
        Private Sub ExportToImage4(sender As Object, e As RoutedEventArgs)
            Using stream = File.Open("c:\temp\xDiagram.png", FileMode.Create)
                Me.xDiagram.ExportToImage(stream, backgroundBrush:=New SolidColorBrush(Colors.BlanchedAlmond))
            End Using
        End Sub
        ' << raddiagram-features-image-export-block_6-vb


    End Class
End Namespace
