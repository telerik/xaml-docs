Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoPreventDialogsFromOpening
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class TestWrapper
            ' >> radscheduleview-howto-prevent-dialogs-from-opening-block_3-vb
            Private Sub RadScheduleView_ShowDialog(sender As Object, e As ShowDialogEventArgs)
                If TypeOf e.DialogViewModel Is AppointmentDialogViewModel Then e.Cancel = True
            End Sub
            ' << radscheduleview-howto-prevent-dialogs-from-opening-block_3-vb
        End Class

        ' >> radscheduleview-howto-prevent-dialogs-from-opening-block_5-vb
        Private Sub RadScheduleView_ShowDialog(sender As Object, e As ShowDialogEventArgs)
            If TypeOf e.DialogViewModel Is ConfirmDialogViewModel Then
                e.DefaultDialogResult = True
                e.Cancel = True
            End If
        End Sub
        ' << radscheduleview-howto-prevent-dialogs-from-opening-block_5-vb
    End Class
    Friend Class Wrapper2323
        ' >> radscheduleview-howto-prevent-dialogs-from-opening-block_7-vb
        Private Sub RadScheduleView_ShowDialog(sender As Object, e As ShowDialogEventArgs)
            Dim dialogViewModel = TryCast(e.DialogViewModel, RecurrenceChoiceDialogViewModel)
            If dialogViewModel IsNot Nothing Then
                dialogViewModel.IsSeriesModeSelected = True
            End If
        End Sub
        ' << radscheduleview-howto-prevent-dialogs-from-opening-block_7-vb
    End Class

End Namespace
