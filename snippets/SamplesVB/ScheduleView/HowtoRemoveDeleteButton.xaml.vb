Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoRemoveDeleteButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radscheduleview-howto-remove-delete-button-block_7-vb
        Private Sub ScheduleView_ShowDialog(sender As Object, e As ShowDialogEventArgs)
            If TypeOf e.DialogViewModel Is ConfirmDialogViewModel Then
                e.DefaultDialogResult = False
                e.Cancel = True
            End If
        End Sub
        ' << radscheduleview-howto-remove-delete-button-block_7-vb

    End Class
    ' >> radscheduleview-howto-remove-delete-button-block_2-vb
    Public Class CustomAppointmentStyleSelector
        Inherits OrientedAppointmentItemStyleSelector
        Public Property CustomHorizontalStyle As Style

        Public Property CustomVerticalStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As Style
            If activeViewDefinition.GetOrientation() = Orientation.Horizontal Then
                Return CustomHorizontalStyle
            ElseIf activeViewDefinition.GetOrientation() = Orientation.Vertical Then
                Return CustomVerticalStyle
            End If

            Return MyBase.SelectStyle(item, container, activeViewDefinition)
        End Function
    End Class
    ' << radscheduleview-howto-remove-delete-button-block_2-vb
End Namespace
