Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Resources

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> raddiagram-localization-block_1-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = DiagramResources.ResourceManager
}
            ' << raddiagram-localization-block_1-vb
        End Sub


        ' >> raddiagram-localization-block_3-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "Diagram_Rotate"
                        Return "Rotate"
                    Case "Auto_fit"
                        Return "Auto Fit"
                    'SettingsPane parts localization strings
                    Case "SettingsPane_SizeTab"
                        Return "Size"
                    Case "SettingsPane_HomeTab"
                        Return "Home"
                    Case "SettingsPane_Copy"
                        Return "Copy"
                    Case "SettingsPane_Cut"
                        Return "Cut"
                    Case "SettingsPane_Paste"
                        Return "Paste"
                    Case "SettingsPane_Delete"
                        Return "Delete"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << raddiagram-localization-block_3-vb
        Public Class CustomLocalizationManager2
            Inherits LocalizationManager
            ' >> raddiagram-localization-block_4-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "Diagram_Rotate"
                        Return DiagramResources.Diagram_Rotate
                        '----------------------
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << raddiagram-localization-block_4-vb
        End Class
        Private Class DiagramResources
            Private Shared _Diagram_Rotate As String, _ResourceManager As System.Resources.ResourceManager

            Public Shared Property Diagram_Rotate As String
                Get
                    Return _Diagram_Rotate
                End Get
                Friend Set(value As String)
                    _Diagram_Rotate = value
                End Set
            End Property

            Public Shared Property ResourceManager As ResourceManager
                Get
                    Return _ResourceManager
                End Get
                Friend Set(value As ResourceManager)
                    _ResourceManager = value
                End Set
            End Property
        End Class
    End Class
End Namespace
