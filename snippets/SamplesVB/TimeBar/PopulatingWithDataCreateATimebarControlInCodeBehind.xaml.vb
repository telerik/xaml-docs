Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.TimeBar
    Public Partial Class PopulatingWithDataCreateATimebarControlInCodeBehind
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Wrapper5()
            ' >> radtimebar-populating-with-data-create-a-timebar-control-in-code-behind-block_2-vb

            Dim sparkline As RadAreaSparkline = New RadAreaSparkline()
            Dim r As Random = New Random()
            Dim data As List(Of Integer) = New List(Of Integer)()
            Dim currentDate = Date.Today

            While currentDate < Date.Today.AddDays(100)
                data.Add(r.Next(0, 60))
                currentDate = currentDate.AddDays(1)
            End While
            sparkline.ItemsSource = data
            ' << radtimebar-populating-with-data-create-a-timebar-control-in-code-behind-block_2-vb
        End Sub
        Private sparkline As RadLinearSparkline
        Private Sub Wrapper66()
            ' >> radtimebar-populating-with-data-create-a-timebar-control-in-code-behind-block_4-vb
            Dim timebar As RadTimeBar = New RadTimeBar()
            timebar.BeginInit()
            timebar.Width = 950
            timebar.Height = 250
            timebar.PeriodStart = New DateTime(2010, 1, 1)
            timebar.PeriodEnd = New DateTime(2012, 1, 1)
            timebar.VisiblePeriodStart = New DateTime(2010, 2, 14)
            timebar.VisiblePeriodEnd = New DateTime(2011, 6, 2)
            timebar.SelectionStart = New DateTime(2010, 5, 14)
            timebar.SelectionEnd = New DateTime(2010, 6, 14)
            timebar.Intervals.Add(New MonthInterval())
            timebar.Intervals.Add(New WeekInterval())
            timebar.Intervals.Add(New DayInterval())
            timebar.EndInit()
            timebar.Content = sparkline

            Content = timebar
            ' << radtimebar-populating-with-data-create-a-timebar-control-in-code-behind-block_4-vb
        End Sub


    End Class
End Namespace
