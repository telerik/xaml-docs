Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesParsingWithoutSeparators
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example2Method()
            ' >> raddatetimepicker-features-parsing-without-separators-example_2_setting_the_allowparsingwithoutseparator_in_code-vb
            Me.radDateTimePicker.AllowParsingWithoutSeparator = True
            ' << raddatetimepicker-features-parsing-without-separators-example_2_setting_the_allowparsingwithoutseparator_in_code-vb
        End Sub
    End Class
End Namespace
