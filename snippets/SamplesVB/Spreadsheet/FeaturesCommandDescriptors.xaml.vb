Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets.Commands.Descriptors
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets
Imports Telerik.Windows.Controls.Spreadsheet.Commands.Descriptors
Imports System.Windows.Input
Imports System

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesCommandDescriptors
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-command-descriptors-block_1-vb

        Friend Class CustomDescriptors
            Inherits WorksheetCommandDescriptors
            Private openCommand As ICommand
            Private openFileField As CommandDescriptor
            Private owner As RadWorksheetEditor

            Public Sub New(owner As RadWorksheetEditor)
                MyBase.New(owner)
                Me.owner = owner
                InitializeCommands()
            End Sub
            Public Overrides ReadOnly Property OpenFile As CommandDescriptor
                Get
                    Return openFileField
                End Get
            End Property

            Private Sub InitializeCommands()
                openCommand = New DelegateCommand(Sub(p) MessageBox.Show("Open command executed."))
                openFileField = New CommandDescriptor(openCommand)
                owner.KeyBindings.RegisterCommand(New DelegateCommand(Sub(p) openCommand.Execute(Nothing)), Key.O, ModifierKeys.Control, Nothing)

            End Sub
        End Class


        ' << radspreadsheet-features-command-descriptors-block_1-vb

        ' >> radspreadsheet-features-command-descriptors-block_2-vb

        Private Sub RadSpreadsheet_ActiveSheetEditorChanged(sender As Object, e As EventArgs)
            Dim editor = CType(radSpreadsheet.ActiveSheetEditor, RadWorksheetEditor)
            If editor IsNot Nothing Then
                editor.RadWorksheetCommandDescriptors = New CustomDescriptors(editor)
            End If

        End Sub



        ' << radspreadsheet-features-command-descriptors-block_2-vb

    End Class
End Namespace
