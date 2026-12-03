Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class HowtoUiRestrictingNumberOfVisibleRowsAndColumns
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-howto-ui-restricting-number-of-visible-rows-and-columns-block_1-vb
            radSpreadsheet.VisibleSize = New SizeI(50, 100)
            ' << radspreadsheet-howto-ui-restricting-number-of-visible-rows-and-columns-block_1-vb
        End Sub



    End Class
End Namespace
