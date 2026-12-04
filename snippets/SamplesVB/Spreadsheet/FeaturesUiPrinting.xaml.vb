Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Spreadsheet
Imports Telerik.Documents.Spreadsheet.FormatProviders

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesUiPrinting
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-features-ui-printing-block_1-vb

            Dim printWhatSettings As PrintWhatSettings = New PrintWhatSettings(ExportWhat.ActiveSheet, False)
            radSpreadsheet.Print(printWhatSettings)
            ' << radspreadsheet-features-ui-printing-block_1-vb

            ' >> radspreadsheet-features-ui-printing-block_2-vb

            Dim printWhatSettings1 As PrintWhatSettings = New PrintWhatSettings(ExportWhat.ActiveSheet, False)

            ' Prints showing the print dialog.
            radSpreadsheet.Print(printWhatSettings1)

            ' Prints silently to the default printer without showing the print dialog.
            radSpreadsheet.Print(printWhatSettings1, New PrintDialog())

            ' << radspreadsheet-features-ui-printing-block_2-vb
        End Sub



    End Class
End Namespace
