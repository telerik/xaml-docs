Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesDateSelectionModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Partial Class MainWindow
            Private dateTimePicker As RadDateTimePicker

            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> raddatetimepicker-features-date-selection-modes-example_2_setting_the_dateselectionmode_property_programmatically-vb
        Public Partial Class MainWindow
            Inherits Window
            Public Sub New()
                InitializeComponent()
                dateTimePicker.DateSelectionMode = Telerik.Windows.Controls.Calendar.DateSelectionMode.Month
            End Sub

        End Class
        ' << raddatetimepicker-features-date-selection-modes-example_2_setting_the_dateselectionmode_property_programmatically-vb
    End Class
End Namespace
