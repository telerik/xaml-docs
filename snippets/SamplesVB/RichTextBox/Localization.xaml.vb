Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ConfigureLocalization()
            ' >> radrichtextbox-localization-block_1-vb
            LocalizationManager.Manager = New LocalizationManager() With {
        .ResourceManager = RadRichTextBoxResources.ResourceManager

    }
            ' << radrichtextbox-localization-block_1-vb

            ' >> radrichtextbox-localization-block_2-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radrichtextbox-localization-block_2-vb
        End Sub

        ' >> radrichtextbox-localization-block_3-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Documents_FindReplaceDialog_FindNext"
                        Return "Weitersuchen"
                    Case "Documents_FindReplaceDialog_Header"
                        Return "Suchen und Ersetzen"
                    Case "Documents_FindReplaceDialog_Replace"
                        Return "Ersetzen"
                    Case "Documents_FindReplaceDialog_ReplaceAll"
                        Return "Alle ersetzen"
                    Case "Documents_FindReplaceDialog_ReplaceWith"
                        Return "Ersetzen durch"
                    Case "Documents_FindReplaceDialog_TextToFind"
                        Return "Suchen nach"
                    Case "Documents_FindReplaceDialog_RestartSearch"
                        Return "Zeigen unten die Multifunktionsleiste"
                    Case "Documents_FindReplaceDialog_SearchedTextNotFound"
                        Return "Der Suchbegriff wurde nicht gefunden"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radrichtextbox-localization-block_3-vb

        Public Class ResourceLocalizationManager
            Inherits LocalizationManager
            ' >> radrichtextbox-localization-block_4-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                '----------------------
                    Case "Documents_FindReplaceDialog_TextToFind"
                        Return MyRadRichTextBoxResources.Documents_FindReplaceDialog_TextToFind
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << radrichtextbox-localization-block_4-vb
        End Class

    End Class
End Namespace
