Imports System.Windows
Imports System
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesAnnotations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtimeline-features-annotations-block_4-vb
        Public Class RadTimelineAnnotationsViewModel
            Public Sub New()
                PeriodStart = New DateTime(2011, 1, 1)
                PeriodEnd = New DateTime(2012, 1, 1)

                GenerateTimelineData()
                GenerateTimelineAnnotationsData()
            End Sub

            Public Property PeriodStart As Date

            Public Property PeriodEnd As Date

            Public Property TimelineItems As List(Of RadTimelineDataItem)

            Public Property TimelineAnnotationItems As List(Of RadTimelineAnnotationDataItem)

            Private Sub GenerateTimelineData()
                Dim r As Random = New Random()
                Dim items As List(Of RadTimelineDataItem) = New List(Of RadTimelineDataItem)()

                Dim [date] = PeriodStart

                While [date] < PeriodEnd
                    items.Add(New RadTimelineDataItem() With {
                        .StartDate = [date],
                        .Duration = TimeSpan.FromDays(r.Next(5, 10))
                    })
                    [date] = [date].AddDays(1)
                End While

                TimelineItems = items
            End Sub

            Private Sub GenerateTimelineAnnotationsData()
                Dim r As Random = New Random()
                Dim items As List(Of RadTimelineAnnotationDataItem) = New List(Of RadTimelineAnnotationDataItem)()

                Dim [date] = PeriodStart

                While [date] < PeriodEnd
                    items.Add(New RadTimelineAnnotationDataItem() With {
    .StartDate = [date],
    .Duration = TimeSpan.FromDays(r.Next(2, 5)),
    .Content = [date].ToShortDateString(),
    .ZIndex = r.Next(0, 300)
})
                    [date] = [date].AddDays(7)
                End While

                TimelineAnnotationItems = items
            End Sub
        End Class

        Public Class RadTimelineDataItem
            Public Property StartDate As Date

            Public Property Duration As TimeSpan
        End Class

        Public Class RadTimelineAnnotationDataItem
            Public Property StartDate As Date

            Public Property Duration As TimeSpan

            Public Property Content As String

            Public Property ZIndex As Integer
        End Class
        ' << radtimeline-features-annotations-block_4-vb

    End Class
End Namespace
