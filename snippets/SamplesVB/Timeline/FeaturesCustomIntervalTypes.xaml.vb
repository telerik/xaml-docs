Imports System.Windows
Imports System
' >> radtimeline-features-custom-interval-types-block_3-vb
Imports Telerik.Windows.Controls.TimeBar

Namespace WpfApplication.SamplesCS.Timeline
    Public Partial Class FeaturesCustomIntervalTypes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.Timeline
    Public Class CustomInterval
        Inherits IntervalBase
        Private Shared ReadOnly formattersField As Func(Of Date, String)()

        Shared Sub New()
            formattersField = New Func(Of Date, String)() {Function([date]) String.Format("My custom interval {0}, {1}", GetNumberOfInterval([date]), [date].ToString("yyyy")), Function([date]) String.Format("Custom interval {0}", GetNumberOfInterval([date])), Function([date]) String.Format("C{0} {1}", GetNumberOfInterval([date]), [date].ToString("yyyy"))}
        End Sub

        Public Overrides Function ExtractIntervalStart([date] As Date) As Date
            Dim firstMonthOfInterval = GetFirstMonthOfInterval([date])
            Return New DateTime([date].Year, firstMonthOfInterval, 1)
        End Function

        Public Overrides Function IncrementByInterval([date] As Date, intervalSpan As Integer) As Date
            Return [date].AddMonths(intervalSpan * 6)
        End Function

        Public Overrides ReadOnly Property Formatters As Func(Of Date, String)()
            Get
                Return formattersField
            End Get
        End Property

        Public Overrides ReadOnly Property MinimumPeriodLength As TimeSpan
            Get
                Return TimeSpan.FromDays(180)
            End Get
        End Property

        Private Shared Function GetNumberOfInterval([date] As Date) As Integer
            Dim number As Integer = ([date].Month - 1) / 6 + 1
            Return number
        End Function

        Private Function GetFirstMonthOfInterval([date] As Date) As Integer
            Dim quarter = GetNumberOfInterval([date])
            Dim firstMonthOfInterval = (quarter - 1) * 6 + 1
            Return firstMonthOfInterval
        End Function
    End Class
    ' << radtimeline-features-custom-interval-types-block_3-vb
End Namespace
