Imports System
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class FeaturesBlackoutdates
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcalendar-features-blackoutdates-block_1-vb
        Public Property BlackoutDates As ObservableCollection(Of Date)
        ' << radcalendar-features-blackoutdates-block_1-vb


    End Class
    Friend Class MyViewModel
        Private BlackoutDates As ObservableCollection(Of Date)

        ' >> radcalendar-features-blackoutdates-block_2-vb
        Public Sub New()
            BlackoutDates = New ObservableCollection(Of Date)() From {
    New DateTime(2012, 8, 6),
    New DateTime(2012, 8, 7),
    New DateTime(2012, 8, 8),
    New DateTime(2012, 8, 9),
    New DateTime(2012, 8, 10),
    New DateTime(2012, 8, 11),
    New DateTime(2012, 8, 12),
    New DateTime(2012, 8, 20),
    New DateTime(2012, 8, 21),
    New DateTime(2012, 8, 22),
    New DateTime(2012, 8, 23),
    New DateTime(2012, 8, 24),
    New DateTime(2012, 8, 25),
    New DateTime(2012, 8, 26)
}
        End Sub
        ' << radcalendar-features-blackoutdates-block_2-vb
    End Class

End Namespace
