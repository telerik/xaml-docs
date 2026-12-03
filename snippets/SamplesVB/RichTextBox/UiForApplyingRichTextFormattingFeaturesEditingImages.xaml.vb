Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.RichTextBoxUI.Menus
Imports Telerik.Windows.Documents.RichTextBoxCommands
Imports Telerik.Windows.Documents.UI
Imports Telerik.Windows.Documents.UI.Layers

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class UiForApplyingRichTextFormattingFeaturesEditingImages
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_1-vb
        Public Class CustomLayersBuilder
            Inherits UILayersBuilder
            Protected Overrides Sub BuildUILayersOverride(uiLayerContainer As IUILayerContainer)
                uiLayerContainer.UILayers.Remove("AdornerLayer")
            End Sub
        End Class
        ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_1-vb

        Private Sub ConfigureImageAdorner()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_2-vb
            Me.radRichTextBox.ImageSelectionAdornerSettings.CanDrag = False
            Me.radRichTextBox.ImageSelectionAdornerSettings.CanResize = False
            Me.radRichTextBox.ImageSelectionAdornerSettings.CanRotate = False
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_2-vb

            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_4-vb
            Me.radRichTextBox.IsImageMiniToolBarEnabled = False
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_4-vb
        End Sub

        ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_5-vb
        Public Class CustomMenuBuilder
            Inherits ContextMenuContentBuilder
            Private radRichTextBox As RadRichTextBox

            Public Sub New(radRichTextBox As RadRichTextBox)
                MyBase.New()
                Me.radRichTextBox = radRichTextBox
            End Sub

            Protected Overrides Function CreateImageCommands() As ContextMenuGroup
                Dim imageCommands As ContextMenuGroup = New ContextMenuGroup(ContextMenuGroupType.ImageCommands)
                imageCommands.Add(RadMenuItemFactory.CreateMenuItem(LocalizationManager.GetString("Documents_ContextMenu_Image_InsertCaption"), "16/InsertCaption.png", radRichTextBox.Commands.ShowInsertCaptionDialogCommand))

                Return imageCommands
            End Function
        End Class

        Friend NotInheritable Class RadMenuItemFactory
            Private Const BaseImagePath As String = "/Telerik.Windows.Controls.RichTextBoxUI;component/Images/MSOffice/"

            Public Shared Function CreateMenuItem(text As String, relativePath As String) As RadMenuItem
                Return CreateMenuItem(text, relativePath, Nothing, Nothing)
            End Function

            Public Shared Function CreateMenuItem(text As String, imageRelativePath As String, command As RichTextBoxCommandBase, Optional commandParameter As Object = Nothing) As RadMenuItem
                Dim menuItem As RadMenuItem = New RadMenuItem()
                menuItem.Header = text

                If Not Equals(imageRelativePath, Nothing) Then
                    menuItem.Icon = New Controls.Image() With {
                        .Source = New BitmapImage(New Uri(BaseImagePath & imageRelativePath, UriKind.Relative)),
                        .Stretch = Stretch.None
                    }
                End If

                menuItem.Command = command

                If commandParameter IsNot Nothing Then
                    menuItem.CommandParameter = commandParameter
                End If

                Return menuItem
            End Function
        End Class
        ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_5-vb

        Private Sub ConfigureContextMenu()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_6-vb
            Dim contextMenu = CType(Me.radRichTextBox.ContextMenu, RichTextBoxUI.ContextMenu)
            contextMenu.ContentBuilder = New CustomMenuBuilder(Me.radRichTextBox)
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-editing-images-block_6-vb
        End Sub

    End Class
End Namespace
