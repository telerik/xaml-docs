Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class StylesAndTemplatesStylingTimeruleritems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class

    ' >> radscheduleview-styles-and-templates-styling-timeruleritems-block_6-vb
    Public Class CustomTimeRulerItemStyleSelector
        Inherits OrientedTimeRulerItemStyleSelector
        Public Property MinorTickLineStyle As Style
        Public Property MajorTickLineStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDeifinition As ViewDefinitionBase) As Style
            If TypeOf container Is TimeRulerLine Then
                Dim tick As TickData = TryCast(item, TickData)
                If tick.Type = TickType.Major Then
                    Return MajorTickLineStyle
                End If
                Return MinorTickLineStyle
            End If
            Return MyBase.SelectStyle(item, container, activeViewDeifinition)
        End Function
    End Class
    ' << radscheduleview-styles-and-templates-styling-timeruleritems-block_6-vb
End Namespace
