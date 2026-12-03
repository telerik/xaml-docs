Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class PopulatingWithDataBindingToObject
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radradialmenu-populating-with-data-binding-to-object-block_1-vb
        Public Class CustomMenuItem
            Implements IRadialMenuItem
            Public Property CanUserSelect As Boolean Implements IRadialMenuItem.CanUserSelect
            Public Property Command As System.Windows.Input.ICommand Implements IRadialMenuItem.Command
            Public Property CommandParameter As Object Implements IRadialMenuItem.CommandParameter
            Public Property CommandTarget As UIElement Implements IRadialMenuItem.CommandTarget
            Public Property ContentSectorBackground As Brush Implements IRadialMenuItem.ContentSectorBackground
            Public Property GroupName As String Implements IRadialMenuItem.GroupName
            Public Property Header As Object Implements IRadialMenuItem.Header
            Public Property IconContent As Object Implements IRadialMenuItem.IconContent
            Public Property IsSelected As Boolean Implements IRadialMenuItem.IsSelected
            Public Property ItemsSource As IEnumerable(Of IRadialMenuItem) Implements IRadialMenuItem.ItemsSource
            Public Property ToolTipContent As Object Implements IRadialMenuItem.ToolTipContent
        End Class
        ' << radradialmenu-populating-with-data-binding-to-object-block_1-vb

        ' >> radradialmenu-populating-with-data-binding-to-object-block_2-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Public Property MenuItems As ObservableCollection(Of CustomMenuItem)

            Public Sub New()
                MenuItems = GetMenuItems()
            End Sub

            Private Function GetMenuItems() As ObservableCollection(Of CustomMenuItem)
                Dim collection = New ObservableCollection(Of CustomMenuItem)()

                Dim fileItem = New CustomMenuItem With {
                    .Header = "File"
                }
                collection.Add(fileItem)

                Dim uploadItem = New CustomMenuItem With {
                    .Header = "Upload"
                }
                collection.Add(uploadItem)

                Dim mailItem = New CustomMenuItem With {
                    .Header = "Mail"
                }
                mailItem.ItemsSource = New ObservableCollection(Of CustomMenuItem) From {
    New CustomMenuItem With {
        .Header = "Inbox"
    },
    New CustomMenuItem With {
        .Header = "Drafts"
    },
    New CustomMenuItem With {
        .Header = "Sent"
    },
    New CustomMenuItem With {
        .Header = "Deleted"
    }
}
                collection.Add(mailItem)

                Dim favoritesItem = New CustomMenuItem With {
                    .Header = "Favorites"
                }
                collection.Add(favoritesItem)

                Return collection
            End Function
        End Class
        ' << radradialmenu-populating-with-data-binding-to-object-block_2-vb

    End Class
End Namespace
