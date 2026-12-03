Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.Calculator
    Public Partial Class Calculatorpicker
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalculator-calculatorpicker-opening_the_drop_down_content_in_code-vb
            Me.calculatorPicker.IsDropDownOpen = True
            ' << radcalculator-calculatorpicker-opening_the_drop_down_content_in_code-vb
        End Sub



        ' >> radcalculator-calculatorpicker-defining_a_model_for_the_radgridview_rows-vb
        Public Class RowInfo
            Public Property Name As String
            Public Property Value As Double
        End Class
        ' << radcalculator-calculatorpicker-defining_a_model_for_the_radgridview_rows-vb

        ' >> radcalculator-calculatorpicker-populating_the_data_source-vb
        Public Sub Example()
            Me.InitializeComponent()
            Dim source = New ObservableCollection(Of RowInfo)()
            For i = 0 To 9
                source.Add(New RowInfo() With {
                    .Name = "Item " & i.ToString(),
                    .Value = 5
                })
            Next
            DataContext = source
        End Sub
        ' << radcalculator-calculatorpicker-populating_the_data_source-vb
    End Class
End Namespace
