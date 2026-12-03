Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.SpellChecker
    Public Module RadSpellCheckerResources
        Public ReadOnly Property ResourceManager As System.Resources.ResourceManager = New System.Resources.ResourceManager(GetType(RadSpellCheckerResources))
    End Module

    Public Module MyRadSpellcheckerResources
        Public ReadOnly Property Documents_SpellCheckingDialog_Header As String = "Header"
    End Module

    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radspellchecker-localization-block_1-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = ResourceManager
}
            ' << radspellchecker-localization-block_1-vb
        End Sub

        Private Sub Block3Method()
            ' >> radspellchecker-localization-block_3-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radspellchecker-localization-block_3-vb
        End Sub

        ' >> radspellchecker-localization-block_4-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Documents_SpellCheckingDialog_Header"
                        Return "New Header"
                    Case "Documents_SpellCheckingDialog_NotInDictionary"
                        Return "New NotInDictionary Notification"
                    Case "Documents_SpellCheckingDialog_IgnoreAll"
                        Return "New Ignore All"
                    Case "Documents_SpellCheckingDialog_AddToDictionary"
                        Return "New Add to Dictionary"
                    Case "Documents_SpellCheckingDialog_ChangeTo"
                        Return "New Change to"
                    Case "Documents_SpellCheckingDialog_Change"
                        Return "New Change"
                    Case "Documents_SpellCheckingDialog_Suggestions"
                        Return "New Suggestions"
                    Case "Documents_SpellCheckingDialog_EditCustomDictionary"
                        Return "New Show EditCustomDictionary"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radspellchecker-localization-block_4-vb

        Public Class CustomLocalizationManager2
            Inherits LocalizationManager
            ' >> radspellchecker-localization-block_5-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "Documents_SpellCheckingDialog_Header"
                        Return Documents_SpellCheckingDialog_Header
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << radspellchecker-localization-block_5-vb
        End Class

    End Class
End Namespace
