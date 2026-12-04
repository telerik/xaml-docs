Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class StylesAndTemplatesAppointmentStyle
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radscheduleview-styles-and-templates-appointment-style-block_5-vb
    Public Class AppointmentStyleSelector
        Inherits OrientedAppointmentItemStyleSelector
        Public Property Room402AHorizontalStyle As Style
        Public Property Room401BHorizontalStyle As Style
        Public Property Room605AHorizontalStyle As Style

        Public Property Room402AVerticalStyle As Style
        Public Property Room401BVerticalStyle As Style
        Public Property Room605AVerticalStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As Style
            Dim appointment As IAppointment = TryCast(item, IAppointment)
            If appointment Is Nothing Then
                Return MyBase.SelectStyle(item, container, activeViewDefinition)
            End If
            Dim resource As IResource = appointment.Resources.OfType(Of IResource)().FirstOrDefault(Function(r) Equals(r.ResourceType, "Room"))

            If resource IsNot Nothing Then
                If activeViewDefinition.GetOrientation() = Orientation.Horizontal Then
                    Select Case resource.ResourceName
                        Case "402A"
                            Return Room402AHorizontalStyle
                        Case "401B"
                            Return Room401BHorizontalStyle
                        Case "605A"
                            Return Room605AHorizontalStyle
                        Case Else
                    End Select
                Else
                    Select Case resource.ResourceName
                        Case "402A"
                            Return Room402AVerticalStyle
                        Case "401B"
                            Return Room401BVerticalStyle
                        Case "605A"
                            Return Room605AVerticalStyle
                        Case Else
                    End Select
                End If
            End If
            Return MyBase.SelectStyle(item, container, activeViewDefinition)
        End Function
    End Class
    ' << radscheduleview-styles-and-templates-appointment-style-block_5-vb
End Namespace
