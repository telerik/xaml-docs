Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Data
Imports System.Globalization
Imports System

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline
    ' >> radtimeline-features-grouping-block_2-vb
    Public Class RadTimelineDataItem
        Public Property StartDate As Date

        Public Property Duration As TimeSpan

        Public Property GroupName As String
    End Class

    Public Class RadTimelineGroupingViewModel
        Public Sub New()
            PeriodStart = Date.Today
            PeriodEnd = Date.Today.AddYears(1)
            VisiblePeriodStart = Date.Today
            VisiblePeriodEnd = Date.Today.AddMonths(1)

            GenerateTimelineData()
        End Sub

        Public Property PeriodStart As Date

        Public Property PeriodEnd As Date

        Public Property VisiblePeriodStart As Date

        Public Property VisiblePeriodEnd As Date

        Public Property TimelineItems As ObservableCollection(Of RadTimelineDataItem)

        Private Sub GenerateTimelineData()
            Dim random As Random = New Random()
            Dim items As ObservableCollection(Of RadTimelineDataItem) = New ObservableCollection(Of RadTimelineDataItem)()

            Dim [date] = PeriodStart

            While [date] < PeriodEnd
                items.Add(New RadTimelineDataItem() With {
                    .StartDate = [date],
                    .Duration = TimeSpan.FromDays(random.Next(0, 10)),
                    .GroupName = String.Format("Group{0}", random.Next(1, 4))
                })
                [date] = [date].AddDays(2)
            End While

            TimelineItems = items
        End Sub
    End Class
    ' << radtimeline-features-grouping-block_2-vb
End Namespace

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesGrouping
        ' >> radtimeline-features-grouping-block_9-vb
        Public Class GroupKeyToIsExpandedConverter
            Implements IValueConverter
            Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
                Dim groupKey As String = TryCast(value, String)

                If Not Equals(groupKey, Nothing) AndAlso Equals(groupKey, "Group1") Then Return True

                Return False
            End Function

            Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
                Throw New NotImplementedException()
            End Function
        End Class
        ' << radtimeline-features-grouping-block_9-vb

    End Class
End Namespace
