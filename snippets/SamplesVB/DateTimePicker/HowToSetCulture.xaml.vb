Imports System.Globalization
Imports System.Threading
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class HowToSetCulture
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> raddatetimepicker-how-to-set-culture-block_1-vb
            Me.InitializeComponent()

            Dim culture = New CultureInfo("en-US")
            Thread.CurrentThread.CurrentCulture = culture
            Thread.CurrentThread.CurrentUICulture = culture
            ' << raddatetimepicker-how-to-set-culture-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> raddatetimepicker-how-to-set-culture-block_2-vb
            Me.InitializeComponent()

            Dim culture = New CultureInfo("en-US")
            Dim dtfInfo = New DateTimeFormatInfo With {
    .ShortDatePattern = "MM-dd-yyyy",
    .ShortTimePattern = "HH:mm",
    .DateSeparator = "-"
}
            culture.DateTimeFormat = dtfInfo
            Thread.CurrentThread.CurrentCulture = culture
            Thread.CurrentThread.CurrentUICulture = culture
            ' << raddatetimepicker-how-to-set-culture-block_2-vb
        End Sub

        Private Sub Block3Method()
            ' >> raddatetimepicker-how-to-set-culture-block_3-vb
            Me.InitializeComponent()

            Dim culture = New CultureInfo("en-US")
            Dim dtfInfo = New DateTimeFormatInfo With {
    .ShortDatePattern = "MM-dd-yyyy",
    .ShortTimePattern = "HH:mm"
}
            culture.DateTimeFormat = dtfInfo
            Thread.CurrentThread.CurrentCulture = culture
            Thread.CurrentThread.CurrentUICulture = culture
            ' << raddatetimepicker-how-to-set-culture-block_3-vb
        End Sub
    End Class
End Namespace
