Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesUiDataValidation
        Inherits Window
        Private showCircles As Boolean
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-features-ui-data-validation-block_2-vb
            If showCircles Then
                radSpreadsheet.ActiveWorksheetEditor.CircleInvalidData()
            Else
                radSpreadsheet.ActiveWorksheetEditor.ClearInvalidDataCircles()
            End If
            ' << radspreadsheet-features-ui-data-validation-block_2-vb
        End Sub



    End Class
End Namespace
