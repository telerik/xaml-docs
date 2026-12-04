Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class StylesAndTemplatesAppointmentTemplate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-styles-and-templates-appointment-template-block_1-vb
        Public Class Task
            Inherits Appointment
            Private isDoneField As Boolean
            Public Property IsDone As Boolean
                Get
                    Return Storage(Of Task)().isDoneField
                End Get
                Set(value As Boolean)
                    Dim storage = Me.Storage(Of Task)()
                    If storage.isDoneField <> value Then
                        storage.isDoneField = value
                        OnPropertyChanged(Function() IsDone)
                    End If
                End Set
            End Property

        End Class
        ' << radscheduleview-styles-and-templates-appointment-template-block_1-vb



    End Class
    ' >> radscheduleview-styles-and-templates-appointment-template-block_4-vb
    Public Class CustomAppointmentTemplateSelector
        Inherits ScheduleViewDataTemplateSelector
        Public Property DayAppointmentTemplate As DataTemplate
        Public Property DefaultAppointmentTemplate As DataTemplate


        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As DataTemplate
            If TypeOf activeViewDefinition Is WeekViewDefinition Then Return DefaultAppointmentTemplate

            If TypeOf activeViewDefinition Is DayViewDefinition Then Return DayAppointmentTemplate

            Return MyBase.SelectTemplate(item, container, activeViewDefinition)
        End Function
    End Class
    ' << radscheduleview-styles-and-templates-appointment-template-block_4-vb
End Namespace
