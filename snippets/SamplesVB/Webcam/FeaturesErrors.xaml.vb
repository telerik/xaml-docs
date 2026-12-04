Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesErrors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class MainWindow
            Inherits Window
            Private radWebCam As RadWebCam = New RadWebCam()

            Private Sub InitializeComponent()
            End Sub

            ' >> radwebcam-features-errors-block_1-vb
            Public Sub New()
                InitializeComponent()
                AddHandler radWebCam.CameraError, AddressOf RadWebCam_CameraError
            End Sub

            Private Sub RadWebCam_CameraError(sender As Object, e As RoutedEventArgs)
                Dim args = CType(e, CameraErrorEventArgs)
                If args.Error.ErrorState = CameraErrorState.NoCamera Then
                    args.Error.Message = "Cannot detect a camera device."
                End If
            End Sub
            ' << radwebcam-features-errors-block_1-vb
        End Class

    End Class
End Namespace
