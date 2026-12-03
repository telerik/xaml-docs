Imports Telerik.Windows.Controls
Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class HowToImplementCustomParsing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddatetimepicker-how-to-implement-custom-parsing-block_2-vb
        Private Sub radDateTimePicker_ParseDateTimeValue(sender As Object, args As ParseDateTimeEventArgs)
            Dim input As String = args.TextToParse.ToLower()
            Dim formatInfo As DateTimeFormatInfo = New DateTimeFormatInfo()
            Dim monthIndex = 1
            For Each candidateMonth As String In formatInfo.MonthNames
                If input.Contains(candidateMonth.ToLower()) = True Then Exit For
                monthIndex += 1
            Next
            If monthIndex < 12 Then
                args.Result = New DateTime(2010, monthIndex, 1)
            Else
                args.IsParsingSuccessful = False
            End If
        End Sub
        ' << raddatetimepicker-how-to-implement-custom-parsing-block_2-vb
    End Class
End Namespace
