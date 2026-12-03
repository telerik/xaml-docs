Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesTimeindicators
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radScheduleView As RadScheduleView = New RadScheduleView()

        Private Sub ConfigureTimeIndicators()
            ' >> radscheduleview-features-timeindicators-block_2-vb
            Dim collection = New TimeIndicatorsCollection()
            collection.Add(New TimeIndicator() With {
                .Location = CurrentTimeIndicatorLocation.WholeArea
            })
            collection.Add(New TimeIndicator() With {
                .Location = CurrentTimeIndicatorLocation.WholeArea,
                .Offset = New TimeSpan(-2, -15, 0)
            })
            radScheduleView.TimeIndicatorsCollection = collection
            ' << radscheduleview-features-timeindicators-block_2-vb
        End Sub
    End Class
    ' >> radscheduleview-features-timeindicators-block_3-vb
    Public Class CustomTimeIndicator
        Inherits TimeIndicator
        Public Property DateTime As Date

        Public Overrides Function GetDateTime() As Date
            Return DateTime
        End Function
    End Class
    ' << radscheduleview-features-timeindicators-block_3-vb

End Namespace
