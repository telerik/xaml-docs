Imports System.Windows
Imports System.Collections.ObjectModel
Imports System

Namespace WpfApplication.SamplesCS.Menu
    Public Partial Class PopulatingWithDataBindingToDynamicData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmenu-populating-with-data-binding-to-dynamic-data-block_1-vb
        Public Class MenuItem
            Public Sub New()
                SubItems = New ObservableCollection(Of MenuItem)()
            End Sub
            Public Property Text As String
            Public Property IconUrl As Uri
            Public Property SubItems As ObservableCollection(Of MenuItem)
        End Class
        ' << radmenu-populating-with-data-binding-to-dynamic-data-block_1-vb

        ' >> radmenu-populating-with-data-binding-to-dynamic-data-block_3-vb
        Public Function GetMenuItems() As ObservableCollection(Of MenuItem)
            Dim items As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
            Dim fileSubItems As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
            Dim newItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("/Images/newFile.png", UriKind.Relative),
    .Text = "New File"
}
            fileSubItems.Add(newItem)
            Dim openItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("/Images/open.png", UriKind.Relative),
    .Text = "Open File"
}
            fileSubItems.Add(openItem)
            Dim saveItem As MenuItem = New MenuItem() With {
    .IconUrl = New Uri("/Images/save.png", UriKind.Relative),
    .Text = "Save File"
}
            fileSubItems.Add(saveItem)
            Dim fileItem As MenuItem = New MenuItem() With {
    .SubItems = fileSubItems,
    .Text = "File"
}
            items.Add(fileItem)
            Dim editItem As MenuItem = New MenuItem() With {
    .Text = "Edit"
}
            items.Add(editItem)
            Dim viewItem As MenuItem = New MenuItem() With {
    .Text = "View"
}
            items.Add(viewItem)
            Return items
        End Function
        ' << radmenu-populating-with-data-binding-to-dynamic-data-block_3-vb


        ' >> radmenu-populating-with-data-binding-to-dynamic-data-block_5-vb
        Public Sub SetDataSource()
            Me.radMenu.ItemsSource = GetMenuItems()
        End Sub
        ' << radmenu-populating-with-data-binding-to-dynamic-data-block_5-vb

    End Class
End Namespace
