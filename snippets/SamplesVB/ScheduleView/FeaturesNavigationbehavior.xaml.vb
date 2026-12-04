Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesNavigationbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radscheduleview-features-navigationbehavior-block_2-vb
    Public Class CustomNavigationBehavior
        Inherits DefaultNavigationBehavior
        Public Overrides Sub Navigate(data As NavigationData, direction As NavigationDirection)
            ' Prevent navigation for the Home key
            If direction = NavigationDirection.First Then
                Return
                ' Prevent navigation for the End key
            ElseIf direction = NavigationDirection.Last Then
                Return
            End If

            Dim slotSelectionService = data.ServiceProvider.GetService(Of SlotSelectionService)()
            Dim currentSlot = slotSelectionService.GetSelection()

            If currentSlot IsNot Nothing Then
                ' Prevent navigation to the right, if we have selected the slot for 24th of September
                If currentSlot.End.Month = 9 AndAlso currentSlot.End.Day = 24 AndAlso direction = NavigationDirection.Right Then
                    Return
                End If
            End If

            MyBase.Navigate(data, direction)
        End Sub
    End Class
    ' << radscheduleview-features-navigationbehavior-block_2-vb

End Namespace
