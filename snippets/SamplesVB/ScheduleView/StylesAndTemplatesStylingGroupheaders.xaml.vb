Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class StylesAndTemplatesStylingGroupheaders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radscheduleview-styles-and-templates-styling-groupheaders-block_6-vb
    Public Class CustomGroupHeaderStyleSelector
        Inherits OrientedGroupHeaderStyleSelector
        Public Property CalendarStyle As Style

        Public Property DateStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDeifinition As ViewDefinitionBase) As Style
            Dim groupHeader = TryCast(container, GroupHeader)
            If groupHeader IsNot Nothing Then
                Dim groupKey = TryCast(groupHeader.GroupKey, Resource)
                If groupKey IsNot Nothing AndAlso Equals(groupKey.ResourceType, "Calendar") Then
                    Return CalendarStyle
                ElseIf TypeOf groupHeader.GroupKey Is Date Then
                    Return DateStyle
                End If
            End If

            Return MyBase.SelectStyle(item, container, activeViewDeifinition)
        End Function
    End Class
    ' << radscheduleview-styles-and-templates-styling-groupheaders-block_6-vb
End Namespace
