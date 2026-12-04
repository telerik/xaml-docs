Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class FeaturesWorkingWithRadcontextMenu
        Inherits Window
        Private radContextMenu As RadContextMenu

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub AttachContextMenu()
            ' >> radcontextmenu-features-working-with-radcontext-menu-example_1_attach_a_radcontextmenu-vb
            Dim radContextMenu As RadContextMenu = New RadContextMenu()
            Telerik.Windows.Controls.RadContextMenu.SetContextMenu(Me.textBox, radContextMenu)
            ' << radcontextmenu-features-working-with-radcontext-menu-example_1_attach_a_radcontextmenu-vb
        End Sub

        Private Sub AddMenuItems()
            ' >> radcontextmenu-features-working-with-radcontext-menu-example_2_add_menu_items-vb
            Dim radContextMenu As RadContextMenu = New RadContextMenu()
            Dim copyItem As RadMenuItem = New RadMenuItem()
            copyItem.Header = "Copy"
            radContextMenu.Items.Add(copyItem)
            Dim pasteItem As RadMenuItem = New RadMenuItem()
            pasteItem.Header = "Paste"
            radContextMenu.Items.Add(pasteItem)
            Dim cutItem As RadMenuItem = New RadMenuItem()
            cutItem.Header = "Cut"
            radContextMenu.Items.Add(cutItem)
            Telerik.Windows.Controls.RadContextMenu.SetContextMenu(Me.textBox, radContextMenu)
            ' << radcontextmenu-features-working-with-radcontext-menu-example_2_add_menu_items-vb
        End Sub

        Private Sub GetClickedElement()
            ' >> radcontextmenu-features-working-with-radcontext-menu-example_3_get_clicked_element-vb
            Dim item As RadTreeViewItem = radContextMenu.GetClickedElement(Of RadTreeViewItem)()
            ' << radcontextmenu-features-working-with-radcontext-menu-example_3_get_clicked_element-vb
        End Sub
    End Class
End Namespace
