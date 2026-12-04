Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Calendar

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class StylesAndTemplatesDaytemplateselector
        Inherits Window
        Public Sub New()
            ' this.InitializeComponent();
        End Sub
        ' >> radcalendar-styles-and-templates-daytemplateselector-block_1-vb
        Public Class DayButtonTemplateSelector
            Inherits DataTemplateSelector

        End Class
        ' << radcalendar-styles-and-templates-daytemplateselector-block_1-vb



    End Class

    Public Class DayButtonTemplateSelector
        Inherits DataTemplateSelector
        ' >> radcalendar-styles-and-templates-daytemplateselector-block_2-vb
        Public Property DefaultTemplate As DataTemplate
        Public Property BookedDayTemplate As DataTemplate
        Public Property SpecialHolidayTemplate As DataTemplate

        Public Property BookedDays As List(Of Date)
        Public Property SpecialHolidays As List(Of Date)

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim calendarButton = TryCast(item, CalendarButtonContent)
            Dim currDate = calendarButton.Date
            If calendarButton.ButtonType = CalendarButtonType.Date Then
                If BookedDays.Any(Function(a) a.Date.Day = currDate.Day) Then
                    Return BookedDayTemplate
                End If

                If SpecialHolidays.Any(Function(a) a.Date.Day = currDate.Day) Then
                    Return SpecialHolidayTemplate
                End If
            End If

            Return DefaultTemplate
        End Function
        ' << radcalendar-styles-and-templates-daytemplateselector-block_2-vb
    End Class

End Namespace
