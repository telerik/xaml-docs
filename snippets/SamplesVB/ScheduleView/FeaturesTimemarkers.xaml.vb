Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesTimemarkers
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-timemarkers-block_2-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            Public Property Appointments As ObservableCollection(Of Appointment)
            Public Property TimeMarkers As ObservableCollection(Of TimeMarker)

            Public Sub New()
                Appointments = New ObservableCollection(Of Appointment)()
                TimeMarkers = New ObservableCollection(Of TimeMarker)() From {
                New TimeMarker("Busy", New SolidColorBrush(Colors.Red)),
                New TimeMarker("Free", New SolidColorBrush(Colors.Green))
            }
            End Sub
        End Class
        ' << radscheduleview-features-timemarkers-block_2-vb

        Private Sub SetDataContext()
            ' >> radscheduleview-features-timemarkers-block_4-vb
            DataContext = New MyViewModel()
            ' << radscheduleview-features-timemarkers-block_4-vb
        End Sub

    End Class
End Namespace
