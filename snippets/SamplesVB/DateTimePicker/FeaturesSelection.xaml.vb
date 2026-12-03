Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Method()
            ' >> raddatetimepicker-features-selection-block_2-vb
            Me.radDateTimePicker.SelectedValue = New DateTime(2010, 1, 5, 10, 0, 0)
            ' << raddatetimepicker-features-selection-block_2-vb
        End Sub
    End Class
End Namespace
