Imports System.Collections
Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports WpfApplication.SamplesCS.TileView.HowtoAddCloseButtonToRadtileiewitem

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class HowtoAddCloseButtonToRadtileiewitem
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtileview-howto-add-close-button-to-radtileiewitem-block_2-vb
        Public Class DataItem
            Public Property Header As String
            Public Property Content As String
        End Class
        ' << radtileview-howto-add-close-button-to-radtileiewitem-block_2-vb







        ' >> radtileview-howto-add-close-button-to-radtileiewitem-block_13-vb
        Public Partial Class Example
            Inherits UserControl
            Shared Sub New()
                Dim deleteBinding = New CommandBinding(Delete, AddressOf OnDeleteCommandExecute, AddressOf OnCanDeleteCommandExecute)
                CommandManager.RegisterClassCommandBinding(GetType(RadTileViewItem), deleteBinding)
            End Sub

            Private Shared Sub OnCanDeleteCommandExecute(sender As Object, e As CanExecuteRoutedEventArgs)
                e.CanExecute = True
            End Sub

            Private Shared Sub OnDeleteCommandExecute(sender As Object, e As ExecutedRoutedEventArgs)
                Dim tileViewItem = TryCast(sender, RadTileViewItem)
                Dim tileView = TryCast(tileViewItem.ParentTileView, RadTileView)
                If tileViewItem Is Nothing OrElse tileView Is Nothing Then Return

                If tileView.ItemsSource IsNot Nothing Then
                    Dim dataItem = TryCast(tileView.ItemContainerGenerator.ItemFromContainer(tileViewItem), DataItem)

                    ' Note: This will change the DataContext's Items collection.
                    Dim source = TryCast(tileView.ItemsSource, IList)
                    If dataItem IsNot Nothing AndAlso source IsNot Nothing Then source.Remove(dataItem)
                Else
                    tileView.Items.Remove(tileViewItem)
                End If
            End Sub
        End Class
        ' << radtileview-howto-add-close-button-to-radtileiewitem-block_13-vb

    End Class
    Friend Class WrapperClass2
        ' >> radtileview-howto-add-close-button-to-radtileiewitem-block_11-vb
        Public Partial Class Example
            Inherits UserControl
            Shared Sub New()
                Dim deleteBinding = New CommandBinding(Delete, AddressOf OnDeleteCommandExecute, AddressOf OnCanDeleteCommandExecute)
                CommandManager.RegisterClassCommandBinding(GetType(RadTileViewItem), deleteBinding)
            End Sub

            Private Shared Sub OnCanDeleteCommandExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            End Sub

            Private Shared Sub OnDeleteCommandExecute(sender As Object, e As ExecutedRoutedEventArgs)
            End Sub

        End Class
        ' << radtileview-howto-add-close-button-to-radtileiewitem-block_11-vb
    End Class
    ' >> radtileview-howto-add-close-button-to-radtileiewitem-block_4-vb
    Public Class MainViewModel
        Public Property Items As ObservableCollection(Of DataItem)

        Public Sub New()
            Items = New ObservableCollection(Of DataItem)()

            For i = 0 To 1
                Dim dataItem = New DataItem() With {
    .Header = "Item " & i.ToString(),
    .Content = "Lorem ipsum dolor sit amet, consectetur adipiscing elit."
}

                Items.Add(dataItem)
            Next
        End Sub
    End Class
    ' << radtileview-howto-add-close-button-to-radtileiewitem-block_4-vb

    ' >> radtileview-howto-add-close-button-to-radtileiewitem-block_8-vb
    Public Module TileViewCommandsExtension

        Private _Delete As System.Windows.Input.RoutedUICommand
        Sub New()
            Delete = New RoutedUICommand("Deletes a tile view item", "Delete", GetType(TileViewCommandsExtension))
        End Sub

        Public Property Delete As RoutedUICommand
            Get
                Return _Delete
            End Get
            Private Set(value As RoutedUICommand)
                _Delete = value
            End Set
        End Property
    End Module
    ' << radtileview-howto-add-close-button-to-radtileiewitem-block_8-vb
End Namespace
