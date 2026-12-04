Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-events-overview-block_1-vb
        Private Sub ScheduleView_DialogClosing(sender As Object, e As CancelRoutedEventArgs)
            ' cast to CloseDialogEventArgs
            Dim eventArgs = TryCast(e, CloseDialogEventArgs)

            ' you can get the DialogViewModel
            Dim currentDialogViewModel = eventArgs.DialogViewModel

            ' you can also cancel the event
            eventArgs.Cancel = True
        End Sub
        ' << radscheduleview-events-overview-block_1-vb

    End Class
End Namespace
