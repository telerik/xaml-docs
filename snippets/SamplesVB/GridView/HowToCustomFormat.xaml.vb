Imports System.Threading
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToCustomFormat
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-how-to-custom-format-example_1_defining_custom_formatting-vb
            Dim cultureInfo As CultureInfo = New CultureInfo("en-US")
            Dim dateTimeInfo As DateTimeFormatInfo = New DateTimeFormatInfo()
            dateTimeInfo.LongDatePattern = "dd--MMM--yyyy"
            dateTimeInfo.ShortDatePattern = "dd--MMM--yy"
            cultureInfo.DateTimeFormat = dateTimeInfo
            cultureInfo.NumberFormat.NumberGroupSeparator = "/"
            cultureInfo.NumberFormat.NegativeSign = "/"

            Thread.CurrentThread.CurrentCulture = cultureInfo
            Thread.CurrentThread.CurrentUICulture = cultureInfo
            ' << radgridview-how-to-custom-format-example_1_defining_custom_formatting-vb
        End Sub
    End Class
End Namespace
