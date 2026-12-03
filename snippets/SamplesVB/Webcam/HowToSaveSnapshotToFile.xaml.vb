Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media.Imaging
Imports Microsoft.Win32

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class HowToSaveSnapshotToFile
        Inherits Window
        Private radWebCam As RadWebCam = New RadWebCam()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwebcam-how-to-save-snapshot-to-file-block_2-vb
        Private Sub RadWebCam_SnapshotTaken(sender As Object, e As RoutedEventArgs)
            Dim args = CType(e, SnapshotTakenEventArgs)
            Dim dialog As SaveFileDialog = New SaveFileDialog()
            dialog.Filter = "Images|*.png;*.bmp;*.jpg"
            dialog.DefaultExt = ".png"
            dialog.FilterIndex = 0
            If dialog.ShowDialog() = True Then
                Using fileStream = dialog.OpenFile()
                    Dim encoder As BitmapEncoder = New PngBitmapEncoder()
                    encoder.Frames.Add(BitmapFrame.Create(args.Snapshot))
                    encoder.Save(fileStream)
                End Using
            End If
        End Sub
        ' << radwebcam-how-to-save-snapshot-to-file-block_2-vb

        Private Sub Block3Wrapper()
            ' >> radwebcam-how-to-save-snapshot-to-file-block_3-vb
            radWebCam.TakeSnapshot()
            ' << radwebcam-how-to-save-snapshot-to-file-block_3-vb
        End Sub

    End Class
End Namespace
