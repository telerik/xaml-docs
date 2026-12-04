Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtimebar-getting-started-block_3-vb
            Dim timeBar As RadTimeBar = New RadTimeBar()
            timeBar.BeginInit()
            timeBar.PeriodStart = New DateTime(2019, 1, 1, 12, 0, 0)
            timeBar.PeriodEnd = New DateTime(2019, 12, 31, 23, 59, 59)
            timeBar.Intervals.Add(New YearInterval())
            timeBar.Intervals.Add(New MonthInterval())
            timeBar.Intervals.Add(New WeekInterval())
            timeBar.Intervals.Add(New DayInterval())
            timeBar.EndInit()
            ' << radtimebar-getting-started-block_3-vb


        End Sub


        Private Sub Wrapper()
            ' >> radtimebar-getting-started-block_6-vb
            Dim timeBar As RadTimeBar = New RadTimeBar()
            timeBar.BeginInit()
            timeBar.PeriodStart = New DateTime(2019, 1, 1, 12, 0, 0)
            timeBar.PeriodEnd = New DateTime(2019, 12, 31, 23, 59, 59)
            timeBar.VisiblePeriodStart = New DateTime(2019, 3, 14, 23, 59, 59)
            timeBar.VisiblePeriodEnd = New DateTime(2019, 11, 11, 12, 0, 0)
            timeBar.Intervals.Add(New YearInterval())
            timeBar.Intervals.Add(New MonthInterval())
            timeBar.Intervals.Add(New WeekInterval())
            timeBar.Intervals.Add(New DayInterval())
            timeBar.EndInit()
            ' << radtimebar-getting-started-block_6-vb
        End Sub

        Private Sub Wrapper3()
            ' >> radtimebar-getting-started-block_9-vb
            Dim timeBar As RadTimeBar = New RadTimeBar()
            timeBar.BeginInit()
            timeBar.PeriodStart = New DateTime(2019, 1, 1, 12, 0, 0)
            timeBar.PeriodEnd = New DateTime(2019, 12, 31, 23, 59, 59)
            timeBar.VisiblePeriodStart = New DateTime(2019, 3, 14, 12, 0, 0)
            timeBar.VisiblePeriodEnd = New DateTime(2019, 11, 11, 23, 59, 59)
            timeBar.SelectionStart = New DateTime(2019, 6, 1, 12, 0, 0)
            timeBar.SelectionEnd = New DateTime(2019, 8, 25, 23, 59, 59)
            timeBar.Intervals.Add(New YearInterval())
            timeBar.Intervals.Add(New MonthInterval())
            timeBar.Intervals.Add(New WeekInterval())
            timeBar.Intervals.Add(New DayInterval())
            timeBar.EndInit()
            ' << radtimebar-getting-started-block_9-vb
        End Sub

        Private Sub Wrapper4()
            ' >> radtimebar-getting-started-block_12-vb
            Dim timeBar As RadTimeBar = New RadTimeBar()
            timeBar.BeginInit()
            timeBar.PeriodStart = New DateTime(2019, 1, 1, 12, 0, 0)

            timeBar.PeriodEnd = New DateTime(2019, 12, 31, 23, 59, 59)
            timeBar.VisiblePeriodStart = New DateTime(2019, 3, 14, 12, 0, 0)
            timeBar.VisiblePeriodEnd = New DateTime(2019, 11, 11, 23, 59, 59)
            timeBar.SelectionStart = New DateTime(2019, 6, 1, 12, 0, 0)
            timeBar.SelectionEnd = New DateTime(2019, 8, 25, 23, 59, 59)
            timeBar.Intervals.Add(New YearInterval())
            timeBar.Intervals.Add(New MonthInterval())
            timeBar.Intervals.Add(New WeekInterval())
            timeBar.Intervals.Add(New DayInterval())
            timeBar.EndInit()
            timeBar.Content = New RadLinearSparkline()
            ' << radtimebar-getting-started-block_12-vb
        End Sub



        ' >> radtimebar-getting-started-block_14-vb
        Private Shared r As Random = New Random()

        ' You can decide where to use this method. 
        ' For example, you can call it after the InitializeComponent() call of the view where the control is used (ex: MainWindow.xaml.cs).
        Private Sub SetupSparkLineSource()
            Dim data As List(Of Integer) = New List(Of Integer)()
            Dim startDate As Date = New DateTime(2019, 1, 1, 12, 0, 0)
            Dim endDate As Date = New DateTime(2019, 12, 31, 23, 59, 59)
            Dim currentDate = startDate

            While currentDate <= endDate
                data.Add(r.Next(0, 60))
                currentDate = currentDate.AddDays(15)
            End While
            Me.sparkline.ItemsSource = data
        End Sub
        ' << radtimebar-getting-started-block_14-vb

    End Class
End Namespace
