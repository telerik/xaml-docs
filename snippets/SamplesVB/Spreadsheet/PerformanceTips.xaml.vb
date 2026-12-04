Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class PerformanceTips
        Inherits Window
        Private spreadsheetRibbon As FrameworkElement

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-performance-tips-block_1-vb
            Enumerable.FirstOrDefault(spreadsheetRibbon.ChildrenOfType(Of RadRibbonView)()).Items.RemoveAt(0)
            ' << radspreadsheet-performance-tips-block_1-vb
        End Sub



    End Class
End Namespace
