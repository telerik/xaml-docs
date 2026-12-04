Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports System.Windows.Input
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class PopulatingWithDataBindingToDynamicData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_1_the_menuitem_class-vb
        Public Class MenuItem
            Public Sub New()
                SubItems = New ObservableCollection(Of MenuItem)()
            End Sub
            Public Property Text As String
            Public Property IconUrl As Uri
            Public Property IsSeparator As Boolean
            Public Property Command As ICommand
            Public Property SubItems As ObservableCollection(Of MenuItem)
        End Class
        ' << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_1_the_menuitem_class-vb

        ' >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_2_generating_menu_items-vb
        Public Function GetMenuItems() As ObservableCollection(Of MenuItem)
            Dim items As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
            Dim copyItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("Images/copy.png", UriKind.Relative),
    .Text = "Copy"
}
            items.Add(copyItem)
            Dim pasteItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("Images/paste.png", UriKind.Relative),
    .Text = "Paste"
}
            items.Add(pasteItem)
            Dim cutItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("Images/cut.png", UriKind.Relative),
    .Text = "Cut"
}
            items.Add(cutItem)
            Dim separatorItem As MenuItem = New MenuItem() With {
    .IsSeparator = True
}
            items.Add(separatorItem)
            Dim selectAllItem As MenuItem = New MenuItem() With {
    .Text = "Select All"
}
            items.Add(selectAllItem)

            Return items
        End Function
        ' << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_2_generating_menu_items-vb
        Private radContextMenu As RadContextMenu
        Private Sub SetItemsSource()

            ' >> radcontextmenu-populating-with-data-binding-to-dynamic-data-example_3_setting_radcontextmenu_s_itemssource-vb
            radContextMenu.ItemsSource = GetMenuItems()
            ' << radcontextmenu-populating-with-data-binding-to-dynamic-data-example_3_setting_radcontextmenu_s_itemssource-vb
        End Sub
    End Class
End Namespace
