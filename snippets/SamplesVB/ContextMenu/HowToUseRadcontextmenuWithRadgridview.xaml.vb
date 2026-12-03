Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Data
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Module RadGridViewSampleData
        Public Function GetEmployees() As ObservableCollection(Of Object)
            Return New ObservableCollection(Of Object)()
        End Function
    End Module

    Public Partial Class HowToUseRadcontextmenuWithRadgridview
        Inherits Window

        ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_3_the_menuitem_class-vb
        Public Class MenuItem
            Implements INotifyPropertyChanged
            Private isEnabledField As Boolean = True
            Private textField As String
            Private subItemsField As ObservableCollection(Of MenuItem)
            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged
            Public Property IsEnabled As Boolean
                Get
                    Return isEnabledField
                End Get
                Set(value As Boolean)
                    If isEnabledField <> value Then
                        isEnabledField = value
                        OnNotifyPropertyChanged("IsEnabled")
                    End If
                End Set
            End Property
            Public Property Text As String
                Get
                    Return textField
                End Get
                Set(value As String)
                    If Not Equals(textField, value) Then
                        textField = value
                        OnNotifyPropertyChanged("Text")
                    End If
                End Set
            End Property
            Public Property SubItems As ObservableCollection(Of MenuItem)
                Get
                    If subItemsField Is Nothing Then
                        subItemsField = New ObservableCollection(Of MenuItem)()
                    End If
                    Return subItemsField
                End Get
                Set(value As ObservableCollection(Of MenuItem))
                    If subItemsField IsNot value Then
                        subItemsField = value
                        OnNotifyPropertyChanged("SubItems")
                    End If
                End Set
            End Property
            Private Sub OnNotifyPropertyChanged(ptopertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(ptopertyName))
            End Sub
        End Class
        ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_3_the_menuitem_class-vb

        ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_5_the_two_menuitem_collections-vb
        Private headerContextMenuItems As ObservableCollection(Of MenuItem)
        Private rowContextMenuItems As ObservableCollection(Of MenuItem)
        ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_5_the_two_menuitem_collections-vb

        Public Class RadGridViewIntegration
            Private Sub InitializeComponent()
            End Sub
            Private radGridView As RadGridView = New RadGridView()

            ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_6_the_helper_methods_to_populate_the_radcontextmenu-vb
            Public Sub New()
                InitializeComponent()
                radGridView.ItemsSource = GetEmployees()

                InitializeHeaderContextMenuItems()
                InitializeRowContextMenuItems()
            End Sub

            Private Sub InitializeRowContextMenuItems()
                Dim items As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
                Dim addItem As MenuItem = New MenuItem()
                addItem.Text = "Add"
                items.Add(addItem)
                Dim editItem As MenuItem = New MenuItem()
                editItem.Text = "Edit"
                items.Add(editItem)
                Dim deleteItem As MenuItem = New MenuItem()
                deleteItem.Text = "Delete"
                items.Add(deleteItem)
                rowContextMenuItems = items
            End Sub
            Private Sub InitializeHeaderContextMenuItems()
                Dim headerItems As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
                Dim sortItems As ObservableCollection(Of MenuItem) = New ObservableCollection(Of MenuItem)()
                Dim sortAscItem As MenuItem = New MenuItem()
                sortAscItem.Text = "Ascending"
                sortItems.Add(sortAscItem)
                Dim sortDescItem As MenuItem = New MenuItem()
                sortDescItem.Text = "Descending"
                sortItems.Add(sortDescItem)
                Dim sortNoneItem As MenuItem = New MenuItem()
                sortNoneItem.Text = "None"
                sortItems.Add(sortNoneItem)
                Dim sortItem As MenuItem = New MenuItem()
                sortItem.Text = "Sort"
                sortItem.SubItems = sortItems
                headerItems.Add(sortItem)
                Dim moveLeftItem As MenuItem = New MenuItem()
                moveLeftItem.Text = "Move Left"
                headerItems.Add(moveLeftItem)
                Dim moveRightItem As MenuItem = New MenuItem()
                moveRightItem.Text = "Move Right"
                headerItems.Add(moveRightItem)
                headerContextMenuItems = headerItems
            End Sub
            ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_6_the_helper_methods_to_populate_the_radcontextmenu-vb

            Private headerContextMenuItems As ObservableCollection(Of MenuItem)
            Private rowContextMenuItems As ObservableCollection(Of MenuItem)
        End Class

        ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_7_the_clickedheader_and_clickedrow_helper_properties-vb
        Private ReadOnly Property ClickedHeader As GridViewHeaderCell
            Get
                Return Me.GridContextMenu.GetClickedElement(Of GridViewHeaderCell)()
            End Get
        End Property
        Private ReadOnly Property ClickedRow As GridViewRow
            Get
                Return Me.GridContextMenu.GetClickedElement(Of GridViewRow)()
            End Get
        End Property
        ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_7_the_clickedheader_and_clickedrow_helper_properties-vb

        ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_9_the_opened_event_handler_definition-vb
        Private Sub GridContextMenu_Opened(sender As Object, e As RoutedEventArgs)
            If ClickedHeader IsNot Nothing Then
                Me.GridContextMenu.ItemsSource = headerContextMenuItems
            ElseIf ClickedRow IsNot Nothing Then
                Me.radGridView.SelectedItem = ClickedRow.DataContext
                For Each item In rowContextMenuItems
                    item.IsEnabled = True
                Next
                Me.GridContextMenu.ItemsSource = rowContextMenuItems
            Else
                For Each item In rowContextMenuItems
                    If Not item.Text.Equals("Add") Then
                        item.IsEnabled = False
                    End If
                Next
                Me.GridContextMenu.ItemsSource = rowContextMenuItems
            End If
        End Sub
        ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_9_the_opened_event_handler_definition-vb

        ' >> radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_11_the_itemclick_event_handler_definition-vb
        Private Sub GridContextMenu_ItemClick(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item As MenuItem = TryCast(TryCast(e.OriginalSource, RadMenuItem).DataContext, MenuItem)
            Select Case item.Text
                Case "Add"
                    Me.radGridView.BeginInsert()
                Case "Edit"
                    Me.radGridView.BeginEdit()
                Case "Delete"
                    Me.radGridView.Items.Remove(Me.radGridView.SelectedItem)
                Case "Ascending"
                    Me.radGridView.SortDescriptors.Clear()
                    Me.radGridView.SortDescriptors.Add(New SortDescriptor() With {
    .Member = ClickedHeader.Column.UniqueName,
    .SortDirection = ListSortDirection.Ascending
})
                Case "Descending"
                    Me.radGridView.SortDescriptors.Clear()
                    Me.radGridView.SortDescriptors.Add(New SortDescriptor() With {
    .Member = ClickedHeader.Column.UniqueName,
    .SortDirection = ListSortDirection.Descending
})
                Case "None"
                    Me.radGridView.SortDescriptors.Clear()
                Case "Move Left"
                    If ClickedHeader.Column.DisplayIndex > 0 Then ClickedHeader.Column.DisplayIndex -= 1
                Case "Move Right"
                    If ClickedHeader.Column.DisplayIndex < Me.radGridView.Columns.Count - 1 Then ClickedHeader.Column.DisplayIndex += 1
            End Select
        End Sub
        ' << radcontextmenu-how-to-use-radcontextmenu-with-radgridview-example_11_the_itemclick_event_handler_definition-vb
    End Class
End Namespace
