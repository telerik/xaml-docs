Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example1Method()
            ' >> raddatetimepicker-features-commands-example_1_settoday_command-vb
            RadDateTimePickerCommands.Close.Execute(Nothing, Me.dateTimePicker1)
            ' << raddatetimepicker-features-commands-example_1_settoday_command-vb
        End Sub
    End Class
End Namespace
