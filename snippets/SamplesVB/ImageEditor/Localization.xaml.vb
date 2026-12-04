Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Resources

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class Localization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-localization-create_localizationmanager-vb
            LocalizationManager.Manager = New LocalizationManager() With {
    .ResourceManager = MyRadImageEditorResources.ResourceManager
}
            ' << radimageeditor-localization-create_localizationmanager-vb

            ' >> radimageeditor-localization-create_custom_localizationmanager-vb
            LocalizationManager.Manager = New CustomLocalizationManager()
            ' << radimageeditor-localization-create_custom_localizationmanager-vb
        End Sub



        ' >> radimageeditor-localization-localize_strings-vb
        Public Class CustomLocalizationManager
            Inherits LocalizationManager
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    Case "ImageEditor_Resize"
                        Return "New Resize"
                    Case "ImageEditor_CanvasResize"
                        Return "New Canvas Resize"
                    Case "ImageEditor_Rotate90"
                        Return "New Rotate at 90"
                    Case "ImageEditor_Rotate180"
                        Return "New Rotate at 180"
                    Case "ImageEditor_Rotate270"
                        Return "New Rotate at 270"
                    Case "ImageEditor_RoundCorners"
                        Return "New Round Corners"
                    Case "ImageEditor_FlipHorizontal"
                        Return "New Flip Horizontal"
                    Case "ImageEditor_FlipVertical"
                        Return "New Flip Vertical"
                    Case "ImageEditor_Crop"
                        Return "New Crop"
                        '...
                End Select
                Return MyBase.GetStringOverride(key)
            End Function
        End Class
        ' << radimageeditor-localization-localize_strings-vb
        Public Class CustomLocalizationManager2
            Inherits LocalizationManager
            ' >> radimageeditor-localization-localization_using_resource_files-vb
            Public Overrides Function GetStringOverride(key As String) As String
                Select Case key
                    '----------------------
                    Case "ImageEditor_Resize"
                        Return MyRadImageEditorResources.ImageEditor_Resize
                        '----------------------
                End Select

                Return MyBase.GetStringOverride(key)
            End Function
            ' << radimageeditor-localization-localization_using_resource_files-vb
        End Class
    End Class
    Friend Class MyRadImageEditorResources
        Private Shared _ImageEditor_Resize As String, _ResourceManager As System.Resources.ResourceManager

        Public Shared Property ImageEditor_Resize As String
            Get
                Return _ImageEditor_Resize
            End Get
            Friend Set(value As String)
                _ImageEditor_Resize = value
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
End Namespace
