Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesMilitaryparsing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Method()
            ' >> raddatetimepicker-features-militaryparsing-block_2-vb
            Me.radDateTimePicker.Culture = New CultureInfo("en-US")
            Me.radDateTimePicker.Culture.DateTimeFormat.ShortDatePattern = "ddMMyyyy"
            Me.radDateTimePicker.Culture.DateTimeFormat.ShortTimePattern = "HHmm"
            ' << raddatetimepicker-features-militaryparsing-block_2-vb
        End Sub
    End Class
End Namespace
