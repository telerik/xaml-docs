Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Reflection
Imports System

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radimageeditor-getting-started-example_3_load_image_in_radimageeditor-vb
        Public Sub LoadSampleImage()
            ImageExampleHelper.LoadSampleImage(Me.ImageEditor, "RadImageEditor.png")
        End Sub

        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Me.ImageEditor.Commands.Rotate180.Execute(Me.ImageEditor)
        End Sub

        ' << radimageeditor-getting-started-example_3_load_image_in_radimageeditor-vb

        ' >> radimageeditor-getting-started-example_4_imageexamplehelper_used_in_example_3-vb
        Public Class ImageExampleHelper
            Private Shared SampleImageFolder As String = "SampleImages/"

            Public Shared Sub LoadSampleImage(imageEditor As RadImageEditor, image As String)
                Using stream = Application.GetResourceStream(GetResourceUri(SampleImageFolder & image)).Stream
                    imageEditor.Image = New Telerik.Windows.Media.Imaging.RadBitmap(stream)
                    imageEditor.ApplyTemplate()
                    imageEditor.ScaleFactor = 0
                End Using
            End Sub

            Public Shared Function GetResourceUri(resource As String) As Uri
                Dim assemblyName As AssemblyName = New AssemblyName(GetType(ImageExampleHelper).Assembly.FullName)
                Dim resourcePath = "/" & assemblyName.Name & ";component/" & resource
                Dim resourceUri As Uri = New Uri(resourcePath, UriKind.Relative)

                Return resourceUri
            End Function
        End Class
        ' << radimageeditor-getting-started-example_4_imageexamplehelper_used_in_example_3-vb
    End Class
End Namespace
