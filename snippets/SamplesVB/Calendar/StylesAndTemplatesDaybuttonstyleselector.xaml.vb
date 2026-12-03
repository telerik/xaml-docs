Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Calendar

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class StylesAndTemplatesDaybuttonstyleselector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcalendar-styles-and-templates-daybuttonstyleselector-block_1-vb
        Public Class DayButtonStyleSelector
            Inherits StyleSelector
        End Class
        ' << radcalendar-styles-and-templates-daybuttonstyleselector-block_1-vb
        Private Sub NewSelectorMethod()

        End Sub


    End Class
    Namespace SubNameSpace
        ' >> radcalendar-styles-and-templates-daybuttonstyleselector-block_2-vb
        Public Class DayButtonStyleSelector
            Inherits StyleSelector
            Public Property SpecialStyleMonday As Style
        End Class
        ' << radcalendar-styles-and-templates-daybuttonstyleselector-block_2-vb
    End Namespace
    ' >> radcalendar-styles-and-templates-daybuttonstyleselector-block_3-vb
    Public Class DayButtonStyleSelector
        Inherits StyleSelector
        Public Property SpecialStyleMonday As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim content As CalendarButtonContent = TryCast(item, CalendarButtonContent)
            If content IsNot Nothing Then
                If content.[Date].DayOfWeek = DayOfWeek.Monday AndAlso content.ButtonType = CalendarButtonType.[Date] Then
                    Return SpecialStyleMonday
                End If
            End If
            Return MyBase.SelectStyle(item, container)
        End Function
    End Class
    ' << radcalendar-styles-and-templates-daybuttonstyleselector-block_3-vb
End Namespace
