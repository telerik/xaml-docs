Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Resources

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-localization-block_2-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = RibbonResources.ResourceManager
}
            ' << radribbonview-localization-block_2-vb
        End Sub

        Public Class CustomLocalizationManager2
            Inherits LocalizationManager
            ' >> radribbonview-localization-block_6-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "RibbonViewQATMinimize"
                        Return RibbonBarResources.RibbonBarQATMinimize
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
            ' << radribbonview-localization-block_6-vb
        End Class
        ' >> radribbonview-localization-block_4-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "RibbonViewQATMinimize"
                        Return "Minimieren der Multifunktionsleiste"
                    Case "RibbonViewQATCustomize"
                        Return "Anpassen Sie die Symbolleiste"
                    Case "RibbonViewQATShowBelow"
                        Return "Zeigen unten die Multifunktionsleiste"
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radribbonview-localization-block_4-vb
        Private Class RibbonBarResources
            Private Shared _RibbonBarQATMinimize As String

            Public Shared Property RibbonBarQATMinimize As String
                Get
                    Return _RibbonBarQATMinimize
                End Get
                Friend Set(value As String)
                    _RibbonBarQATMinimize = value
                End Set
            End Property
        End Class
        Private Class RibbonResources
            Private Shared _ResourceManager As System.Resources.ResourceManager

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
