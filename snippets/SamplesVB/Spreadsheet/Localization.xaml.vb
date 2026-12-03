Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Module RadSpreadsheetResources
        Public ReadOnly Property ResourceManager As System.Resources.ResourceManager = Nothing
        Public ReadOnly Property Spreadsheet_Workbook As String = String.Empty
    End Module

    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radspreadsheet-localization-block_1-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = ResourceManager
}
            ' << radspreadsheet-localization-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radspreadsheet-localization-block_2-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radspreadsheet-localization-block_2-vb
        End Sub

        ' >> radspreadsheet-localization-block_3-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "Spreadsheet_Workbook"
                        Return Spreadsheet_Workbook
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radspreadsheet-localization-block_3-vb

        Public Class CustomLocalizationManager2
            Inherits LocalizationManager
            ' >> radspreadsheet-localization-block_4-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Ok"
                        Return "~Ok~"
                    Case "Cancel"
                        Return "~Cancel~"

                        'Insert any other keys that you need.
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << radspreadsheet-localization-block_4-vb
        End Class

    End Class
End Namespace
