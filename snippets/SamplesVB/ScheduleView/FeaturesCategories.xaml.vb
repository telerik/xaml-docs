Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesCategories
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-categories-block_2-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            Public Property Appointments As ObservableCollection(Of Appointment)
            Public Property Categories As ObservableCollection(Of Category)

            Public Sub New()
                Appointments = New ObservableCollection(Of Appointment)()
                Categories = New ObservableCollection(Of Category)() From {
                New Category("Red Category", New SolidColorBrush(Colors.Red)),
                New Category("Orange Category", New SolidColorBrush(Colors.Orange)),
                New Category("Green Category", New SolidColorBrush(Colors.Green))
            }
            End Sub
        End Class
        ' << radscheduleview-features-categories-block_2-vb

        Private Sub SetDataContext()
            ' >> radscheduleview-features-categories-block_4-vb
            DataContext = New MyViewModel()
            ' << radscheduleview-features-categories-block_4-vb
        End Sub

    End Class
End Namespace
