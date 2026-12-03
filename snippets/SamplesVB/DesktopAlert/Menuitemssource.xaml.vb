Imports Telerik.Windows.Controls
Imports System.Collections.ObjectModel
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class Menuitemssource
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddesktopalert-menuitemssource-preparing_the_data-vb
        Public Shared Function GetDesktopAlertMenuItems() As ObservableCollection(Of DesktopAlertMenuItem)
            Dim items As ObservableCollection(Of DesktopAlertMenuItem) = New ObservableCollection(Of DesktopAlertMenuItem)()
            Dim copyItem As DesktopAlertMenuItem = New DesktopAlertMenuItem() With {
    .Header = "Copy"
}
            items.Add(copyItem)
            Dim pasteItem As DesktopAlertMenuItem = New DesktopAlertMenuItem() With {
    .Header = "Paste"
}
            items.Add(pasteItem)
            Dim separatorItem As DesktopAlertMenuItem = New DesktopAlertMenuItem() With {
    .IsSeparator = True
}
            items.Add(separatorItem)
            Dim cutItem As DesktopAlertMenuItem = New DesktopAlertMenuItem() With {
    .Header = "Cut"
}
            items.Add(cutItem)
            Return items
        End Function
        ' << raddesktopalert-menuitemssource-preparing_the_data-vb

        Private Sub SetMenuItemsSource()
            Dim alert As RadDesktopAlert = New RadDesktopAlert()
            ' >> raddesktopalert-menuitemssource-setting_menuitemssource-vb
            alert.MenuItemsSource = GetDesktopAlertMenuItems()
            ' << raddesktopalert-menuitemssource-setting_menuitemssource-vb
        End Sub

        Private Sub SetMenuItemContainerStyle()
            ' >> raddesktopalert-menuitemssource-setting_menuitemcontainerstyle-vb
            Dim alert = New RadDesktopAlert()
            alert.ShowMenuButton = True
            alert.MenuItemsSource = GetDesktopAlertMenuItems()
            alert.MenuItemContainerStyle = TryCast(Resources("DesktopAlertMenuItemContainerStyle"), Style)
            ' << raddesktopalert-menuitemssource-setting_menuitemcontainerstyle-vb
        End Sub
    End Class
End Namespace
