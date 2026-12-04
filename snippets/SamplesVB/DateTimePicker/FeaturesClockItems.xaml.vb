Imports Telerik.Windows.Controls
Imports System
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesClockItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class ClockItemsSample
            Inherits Window
            Private radDateTimePicker As RadDateTimePicker

            Private Sub InitializeComponent()
            End Sub

            ' >> raddatetimepicker-features-clock-items-block_2-vb
            Public Sub New()
                InitializeComponent()
                radDateTimePicker.ClockItemsSource = LoadDataObjects()
            End Sub

            Public Function LoadDataObjects() As ObservableCollection(Of TimeSpan)
                Dim times As ObservableCollection(Of TimeSpan) = New ObservableCollection(Of TimeSpan)() From {
    New TimeSpan(9, 0, 0),
    New TimeSpan(10, 0, 0),
    New TimeSpan(10, 5, 0),
    New TimeSpan(10, 22, 0),
    New TimeSpan(13, 15, 0)
}
                Return times
            End Function
            ' << raddatetimepicker-features-clock-items-block_2-vb
        End Class
    End Class
End Namespace
