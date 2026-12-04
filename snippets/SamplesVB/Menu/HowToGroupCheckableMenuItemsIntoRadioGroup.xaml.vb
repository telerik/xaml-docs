Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows
Imports System.Collections.Generic
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Menu
    Public Partial Class HowToGroupCheckableMenuItemsIntoRadioGroup
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_3-vb
        Private Sub radMenu_ItemClick(sender As Object, e As RadRoutedEventArgs)
            Dim currentItem = TryCast(e.OriginalSource, RadMenuItem)
            If currentItem.IsCheckable AndAlso currentItem.Tag IsNot Nothing Then
                'the place for the radio items logic
            End If
        End Sub
        ' << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_3-vb

        ' >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_4-vb
        Private Function GetSiblingGroupItems(currentItem As RadMenuItem) As List(Of RadMenuItem)
            Dim parentItem = currentItem.ParentOfType(Of RadMenuItem)()
            If parentItem Is Nothing Then
                Return Nothing
            End If
            Dim items As List(Of RadMenuItem) = New List(Of RadMenuItem)()
            For Each item In parentItem.Items
                Dim container As RadMenuItem = TryCast(parentItem.ItemContainerGenerator.ContainerFromItem(item), RadMenuItem)
                If container Is Nothing OrElse container.Tag Is Nothing Then
                    Continue For
                End If
                If container.Tag.Equals(currentItem.Tag) Then
                    items.Add(container)
                End If
            Next
            Return items
        End Function
        ' << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_4-vb

        ' >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_5-vb
        Private Sub radMenu_ItemClick2(sender As Object, e As RadRoutedEventArgs)
            Dim currentItem = TryCast(e.OriginalSource, RadMenuItem)
            If currentItem.IsCheckable AndAlso currentItem.Tag IsNot Nothing Then
                Dim siblingItems = GetSiblingGroupItems(currentItem)
                If siblingItems IsNot Nothing Then
                    For Each item In siblingItems
                        If item IsNot currentItem Then
                            item.IsChecked = False
                        End If
                    Next
                End If
            End If
        End Sub
        ' << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_5-vb

        ' >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_6-vb
        Public Class MenuItem
            Public Property Header As String
            Public Property IsCheckable As Boolean
            Public Property RadioGroup As String
            Public Property IsSeparator As Boolean
            Public Property SubMenuItems As ObservableCollection(Of MenuItem)
        End Class
        ' << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_6-vb

        ' >> radmenu-how-to-group-checkable-menu-items-into-radio-group-block_8-vb
        Public Class ViewModel
            Public Property MenuItems As ObservableCollection(Of MenuItem)

            Public Sub New()
                MenuItems = New ObservableCollection(Of MenuItem) From {
    New MenuItem With {
                .Header = "File",
    .SubMenuItems = New ObservableCollection(Of MenuItem) From {
        New MenuItem With {
                        .Header = "Exit",
                        .IsCheckable = True,
                        .RadioGroup = "1"
                    }
    }
            },
    New MenuItem With {
                .Header = "Options",
    .SubMenuItems = New ObservableCollection(Of MenuItem) From {
        New MenuItem With {
                        .Header = "Radio Button 1.1",
                        .IsCheckable = True,
                        .RadioGroup = "1"
                    },
        New MenuItem With {
                        .Header = "Radio Button 1.2",
                        .IsCheckable = True,
                        .RadioGroup = "1"
                    },
        New MenuItem With {
                        .Header = "Radio Button 1.3",
                        .IsCheckable = True,
                        .RadioGroup = "1"
                    },
        New MenuItem With {
                        .IsSeparator = True
                    },
        New MenuItem With {
                        .Header = "Radio Button 2.1",
                        .IsCheckable = True,
                        .RadioGroup = "2"
                    },
        New MenuItem With {
                        .Header = "Radio Button 2.2",
                        .IsCheckable = True,
                        .RadioGroup = "2"
                    },
        New MenuItem With {
                        .Header = "Radio Button 2.3",
                        .IsCheckable = True,
                        .RadioGroup = "2"
                    }
    }
            }
}
            End Sub
        End Class
        ' << radmenu-how-to-group-checkable-menu-items-into-radio-group-block_8-vb

    End Class
End Namespace
