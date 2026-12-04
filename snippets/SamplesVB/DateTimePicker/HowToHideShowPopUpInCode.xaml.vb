Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class HowToHideShowPopUpInCode
        Inherits Window
        Private radDateTimePicker As RadDateTimePicker

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> raddatetimepicker-how-to-hide-show-pop-up-in-code-block_1-vb
            radDateTimePicker.IsDropDownOpen = True
            ' << raddatetimepicker-how-to-hide-show-pop-up-in-code-block_1-vb
        End Sub
    End Class
End Namespace
