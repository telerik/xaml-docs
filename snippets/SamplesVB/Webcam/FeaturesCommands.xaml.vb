Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Webcam
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwebcam-features-commands-block_2-vb
        Public Sub RegisterCommand()
            Dim commandBinding As CommandBinding = New CommandBinding(RadWebCamCommands.ToggleRecording, AddressOf OnToggleRecordingExecuted, AddressOf OnToggleRecordingCanExecute)
            CommandManager.RegisterClassCommandBinding(GetType(RadWebCam), commandBinding)
        End Sub

        Private Shared Sub OnToggleRecordingCanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            Dim webCam As RadWebCam = TryCast(sender, RadWebCam)
            e.CanExecute = webCam IsNot Nothing AndAlso Not String.IsNullOrEmpty(webCam.RecordingFilePath)
        End Sub

        Private Shared Sub OnToggleRecordingExecuted(sender As Object, e As ExecutedRoutedEventArgs)
            Dim webCam = CType(sender, RadWebCam)

            ' Note that in order to use RadWindow you will need to add a reference to "Telerik.Windows.Controls.Navigation.dll" and "Telerik.Windows.Data.dll"
            RadWindow.Confirm("Are you sure?", Sub(s, args)
                                                   If args.DialogResult = True Then
                                                       webCam.IsRecording = webCam.IsRecording Xor True
                                                   End If
                                               End Sub)
            webCam.IsRecording = webCam.IsRecording Xor True
        End Sub
        ' << radwebcam-features-commands-block_2-vb

    End Class
End Namespace
