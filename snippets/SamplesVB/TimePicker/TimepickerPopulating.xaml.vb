Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TimePicker
    Public Partial Class TimepickerPopulating
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtimepicker-timepicker-populating-block_3-vb
            Me.timePicker.SelectedTime = New TimeSpan(15, 0, 0)
            ' << radtimepicker-timepicker-populating-block_3-vb
        End Sub

    End Class

    Public Class DataBinding
        Private radTimePicker As RadTimePicker

        ' >> radtimepicker-timepicker-populating-block_6-vb
        Public Sub New()
            radTimePicker.ClockItemsSource = LoadDataObjects()
        End Sub
        Public Function LoadDataObjects() As ObservableCollection(Of TimeSpan)
            Dim times As ObservableCollection(Of TimeSpan) = New ObservableCollection(Of TimeSpan)() From {
   New TimeSpan(9, 0, 0),
   New TimeSpan(10, 0, 0),
   New TimeSpan(10, 5, 0),
   New TimeSpan(10, 22, 0)
}
            Return times
        End Function
        ' << radtimepicker-timepicker-populating-block_6-vb

    End Class
End Namespace
