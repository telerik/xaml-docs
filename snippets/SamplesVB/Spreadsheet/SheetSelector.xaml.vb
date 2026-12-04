Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Controls

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class SheetSelector
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub OnOptionAClick(sender As Object, e As RoutedEventArgs)
        End Sub

        Private Sub OnOptionBClick(sender As Object, e As RoutedEventArgs)
        End Sub

        Private Class Example1
            ' >> radspreadsheet-sheet-selector-block_3-vb
            Private Sub RadSpreadsheet_Loaded(sender As Object, e As RoutedEventArgs)
                Dim spreadsheet = CType(sender, RadSpreadsheet)

                ' remove the last two options
                spreadsheet.SheetSelectorContextMenu.Items.RemoveAt(spreadsheet.SheetSelectorContextMenu.Items.Count - 1)
                spreadsheet.SheetSelectorContextMenu.Items.RemoveAt(spreadsheet.SheetSelectorContextMenu.Items.Count - 1)

                ' add a new option
                Dim newMenuItem = New RadMenuItem()
                newMenuItem.Header = "My option"
                AddHandler newMenuItem.Click, Sub(s, args)
                                                  ' implement the click logic here
                                              End Sub
                spreadsheet.SheetSelectorContextMenu.Items.Add(newMenuItem)
            End Sub
            ' << radspreadsheet-sheet-selector-block_3-vb
        End Class

        Private Class Example2
            Private newRadContextMenuInstance As RadContextMenu

            ' >> radspreadsheet-sheet-selector-block_5-vb
            Private Sub RadSpreadsheet_Loaded(sender As Object, e As RoutedEventArgs)
                Dim spreadsheet = CType(sender, RadSpreadsheet)
                Dim sheetSelector = spreadsheet.FindChildByType(Of RadSpreadsheetSheetSelector)()

                ' getting the menu
                Dim contextMenu As RadContextMenu = sheetSelector.GetContextMenu()

                ' setting the menu
                sheetSelector.SetContextMenu(newRadContextMenuInstance)
            End Sub
            ' << radspreadsheet-sheet-selector-block_5-vb
        End Class

    End Class
End Namespace
