Imports System.Windows
Imports Telerik.Documents.Spreadsheet.Model.Protection

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesProtection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-protection-block_2-vb
        Private Sub OnProtectButtonClicked(sender As Object, e As RoutedEventArgs)
            Me.radSpreadsheet.ActiveWorksheet.Protect("Telerik", WorksheetProtectionOptions.Default)
        End Sub

        Private Sub OnUnprotectButtonClicked(sender As Object, e As RoutedEventArgs)
            Me.radSpreadsheet.ActiveWorksheet.Unprotect("Telerik")
        End Sub
        ' << radspreadsheet-features-protection-block_2-vb

    End Class
End Namespace
