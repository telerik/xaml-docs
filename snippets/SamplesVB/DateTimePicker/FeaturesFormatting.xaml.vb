Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesFormatting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block3Method()
            ' >> raddatetimepicker-features-formatting-block_3-vb
            Me.radDateTimePicker.Culture = New CultureInfo("de")
            ' << raddatetimepicker-features-formatting-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> raddatetimepicker-features-formatting-block_4-vb
            Me.radDateTimePicker.Culture = New CultureInfo("en-US")
            Me.radDateTimePicker.Culture.DateTimeFormat.ShortDatePattern = "dd-MMM"
            Me.radDateTimePicker.Culture.DateTimeFormat.ShortTimePattern = "h tt"
            ' << raddatetimepicker-features-formatting-block_4-vb
        End Sub
    End Class
End Namespace
