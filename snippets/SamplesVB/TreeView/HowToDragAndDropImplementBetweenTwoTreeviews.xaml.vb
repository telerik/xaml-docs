Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Media.Imaging
Imports System.Linq
Imports System
Imports Telerik.Windows.Controls.TreeView
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class MainPage
        Inherits Window

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_3-vb
        Public Class MediaFile
            Public Property ImageTitle As String
            Public Property ImageFilePath As String
        End Class
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_3-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_5-vb
        Public Class PartitionViewModel
            Public Sub New()
                MediaFiles = New ObservableCollection(Of MediaFile)()
            End Sub

            Public Property Name As String
            Public Property MediaFiles As ObservableCollection(Of MediaFile)
        End Class
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_5-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_7-vb
        Public Class Resource
            Public Property ImageFilePath As BitmapImage
            Public Property Title As String
        End Class
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_7-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_9-vb
        Public Class ApplicationViewModel
            Public Sub New()
                Resources = New ObservableCollection(Of Resource)()
            End Sub

            Public Property Name As String

            Public Property Resources As ObservableCollection(Of Resource)
        End Class
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_9-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_11-vb
        Public Class MainViewModel
            Public Sub New()
                LocalMachinePartitions = New ObservableCollection(Of PartitionViewModel)()
                Applications = New ObservableCollection(Of ApplicationViewModel)()
                GenetareSampleData()
            End Sub

            Public Property LocalMachinePartitions As ObservableCollection(Of PartitionViewModel)

            Public Property Applications As ObservableCollection(Of ApplicationViewModel)

            Private Sub GenetareSampleData()
                Dim defaultImagePath = "Images/MediaFiles/{0}"
                Dim firstPartishionFiles As ObservableCollection(Of MediaFile) = New ObservableCollection(Of MediaFile)()
                firstPartishionFiles.Add(New MediaFile() With {
                    .ImageTitle = "1PersonalFolders.png",
                    .ImageFilePath = String.Format(defaultImagePath, "Images/1PersonalFolders.png")
                })
                firstPartishionFiles.Add(New MediaFile() With {
                    .ImageTitle = "2DeletedItems.png",
                    .ImageFilePath = String.Format(defaultImagePath, "Images/2DeletedItems.png")
                })
                firstPartishionFiles.Add(New MediaFile() With {
                    .ImageTitle = "3Drafts.png",
                    .ImageFilePath = String.Format(defaultImagePath, "Images/3Drafts.png")
                })

                LocalMachinePartitions.Add(New PartitionViewModel() With {
    .Name = "C:/Images",
    .MediaFiles = firstPartishionFiles
})

                Dim secondPartishionFiles As ObservableCollection(Of MediaFile) = New ObservableCollection(Of MediaFile)()
                secondPartishionFiles.Add(New MediaFile() With {
                    .ImageTitle = "beach_small.png",
                    .ImageFilePath = String.Format(defaultImagePath, "Photos/beach_small.png")
                })
                secondPartishionFiles.Add(New MediaFile() With {
                    .ImageTitle = "forest_small.png",
                    .ImageFilePath = String.Format(defaultImagePath, "Photos/forest_small.png")
                })

                LocalMachinePartitions.Add(New PartitionViewModel() With {
    .Name = "D:/Photos",
    .MediaFiles = secondPartishionFiles
})

                Applications.Add(New ApplicationViewModel() With {
                    .Name = "Web Client"
                })
                Applications.Add(New ApplicationViewModel() With {
                    .Name = "Desktop Client"
                })
            End Sub
        End Class
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_11-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_13-vb
        Public Sub New()
            Me.InitializeComponent()

            Dim viewModelData As MainViewModel = New MainViewModel()

            Me.xLocalMachineTree.ItemsSource = viewModelData.LocalMachinePartitions
            Me.xApplicationTree.ItemsSource = viewModelData.Applications

            Call DragDropManager.AddDragOverHandler(Me.xLocalMachineTree, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnLocalMachineTreeDragOver), True)
            Call DragDropManager.AddDragOverHandler(Me.xApplicationTree, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnApplicationTreeDragOver), True)
            Call DragDropManager.AddDropHandler(Me.xApplicationTree, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnApplicationTreeDrop), True)
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_13-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_15-vb
        Private Sub OnApplicationTreeDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)

            If options Is Nothing Then Return

            Dim draggedItem As MediaFile = TryCast(options.DraggedItems.FirstOrDefault(), MediaFile)
            If draggedItem Is Nothing Then Return

            Dim dropTargetItem = options.DropTargetItem
            If dropTargetItem Is Nothing Then Return

            Dim dropItemModel = dropTargetItem.DataContext
            If dropItemModel Is Nothing Then Return

            Dim dropTree = TryCast(sender, RadTreeView)
            If dropTree IsNot Nothing Then
                If TypeOf dropItemModel Is Resource AndAlso options.DropAction = DropAction.None Then
                    e.Handled = True
                    Return
                End If

                If TypeOf dropItemModel Is ApplicationViewModel OrElse TypeOf dropItemModel Is Resource Then
                    options.DropAction = DropAction.Copy
                    options.UpdateDragVisual()

                    Dim destinationFolder As ApplicationViewModel = Nothing
                    If TypeOf dropItemModel Is ApplicationViewModel Then
                        destinationFolder = TryCast(dropItemModel, ApplicationViewModel)
                    Else
                        destinationFolder = TryCast(options.DropTargetItem.ParentItem.DataContext, ApplicationViewModel)
                    End If

                    If destinationFolder Is Nothing Then Return

                    Dim file As Resource = New Resource() With {
    .ImageFilePath = New BitmapImage(New Uri(draggedItem.ImageFilePath, UriKind.RelativeOrAbsolute)),
    .Title = draggedItem.ImageTitle
}

                    destinationFolder.Resources.Add(file)
                End If
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_15-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_17-vb
        Private Sub OnApplicationTreeDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options Is Nothing Then Return

            Dim dropTargetItem = options.DropTargetItem

            Dim draggedItem = options.DraggedItems.First()
            If dropTargetItem Is Nothing OrElse dropTargetItem IsNot Nothing AndAlso TypeOf options.DropTargetItem.DataContext Is Resource AndAlso options.DropPosition = DropPosition.Inside OrElse TypeOf draggedItem Is PartitionViewModel Then
                options.DropAction = DropAction.None
            End If

            options.UpdateDragVisual()
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_17-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_19-vb
        Private Sub OnLocalMachineTreeDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options IsNot Nothing Then
                options.DropAction = DropAction.None
                options.UpdateDragVisual()

                e.Handled = True
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-two-treeviews-block_19-vb

    End Class
End Namespace
