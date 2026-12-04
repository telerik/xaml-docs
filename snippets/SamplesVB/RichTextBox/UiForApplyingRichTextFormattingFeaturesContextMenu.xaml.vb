Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows
Imports Telerik.Windows.Controls.RichTextBoxUI.Menus

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class UiForApplyingRichTextFormattingFeaturesContextMenu
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub SubscribeToContextMenu()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_2-vb

            Dim contextMenu = CType(radRichTextBox.ContextMenu, RichTextBoxUI.ContextMenu)
            AddHandler contextMenu.Showing, AddressOf RichTextBox_ContextMenuShowing
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_2-vb
        End Sub

        ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_3-vb
        Private Sub RichTextBox_ContextMenuShowing(sender As Object, e As ContextMenuEventArgs)
            If Not radRichTextBox.Document.Selection.IsEmpty Then
                Dim menuItem As RadMenuItem = New RadMenuItem() With {
    .Header = "Change selection foreground"
}
                AddHandler menuItem.Click, AddressOf OnChangeSelectionForeground

                Dim contextMenuGroup As ContextMenuGroup = New ContextMenuGroup()
                contextMenuGroup.Add(menuItem)
                e.ContextMenuGroupCollection.Add(contextMenuGroup)
            End If
        End Sub

        Private Sub OnChangeSelectionForeground(sender As Object, e As RadRoutedEventArgs)
            radRichTextBox.ChangeTextForeColor(Colors.Red)
        End Sub
        ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_3-vb

        ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_4-vb
        Public Class CustomContextMenuBuilder
            Inherits ContextMenuContentBuilder
            Public Overrides Function Construct() As ContextMenuGroupCollection
                Dim groupsCollection = MyBase.Construct()
                If Not RadRichTextBox.Document.Selection.IsEmpty Then
                    Dim menuItem As RadMenuItem = New RadMenuItem() With {
    .Header = "Change selection foreground"
}
                    AddHandler menuItem.Click, AddressOf OnChangeSelectionForeground

                    Dim contextMenuGroup As ContextMenuGroup = New ContextMenuGroup()
                    contextMenuGroup.Add(menuItem)
                    groupsCollection.Add(contextMenuGroup)
                End If
                Return groupsCollection
            End Function

            Private Sub OnChangeSelectionForeground(sender As Object, e As RadRoutedEventArgs)
                RadRichTextBox.ChangeTextForeColor(Colors.Red)
            End Sub
        End Class
        ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_4-vb

        Private Sub SetContextMenuBuilder()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_5-vb
            Dim contextMenu = CType(radRichTextBox.ContextMenu, RichTextBoxUI.ContextMenu)
            contextMenu.ContentBuilder = New CustomContextMenuBuilder()
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_5-vb
        End Sub

        Private Sub CreateContextMenu()
            ' >> radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_6-vb

            radRichTextBox.ContextMenu = New RichTextBoxUI.ContextMenu()
            Dim contextMenu = CType(radRichTextBox.ContextMenu, RichTextBoxUI.ContextMenu)
            contextMenu.ContentBuilder = New CustomContextMenuBuilder()
            ' << radrichtextbox-ui-for-applying-rich-text-formatting-features-context-menu-block_6-vb
        End Sub

    End Class
End Namespace
