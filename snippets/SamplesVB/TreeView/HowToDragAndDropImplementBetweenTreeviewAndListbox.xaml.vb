Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.DragDrop
Imports Telerik.Windows.Controls.TreeView
Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Input
Imports System.Windows.Controls
Imports WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpersBlock7

' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_8-vb
Namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpersBlock7

    Public Class DropIndicationDetails
        Inherits Telerik.Windows.Controls.ViewModelBase
        Private currentDraggedItemField As Object
        Private currentDropPositionField As DropPosition
        Private currentDraggedOverItemField As Object

        Public Property CurrentDraggedOverItem As Object
            Get
                Return currentDraggedOverItemField
            End Get
            Set(value As Object)
                If currentDraggedOverItemField IsNot value Then
                    currentDraggedOverItemField = value
                    MyBase.OnPropertyChanged("CurrentDraggedOverItem")
                End If
            End Set
        End Property

        Public Property DropIndex As Integer

        Public Property CurrentDropPosition As DropPosition
            Get
                Return currentDropPositionField
            End Get
            Set(value As DropPosition)
                If currentDropPositionField <> value Then
                    currentDropPositionField = value
                    MyBase.OnPropertyChanged("CurrentDropPosition")
                End If
            End Set
        End Property

        Public Property CurrentDraggedItem As Object
            Get
                Return currentDraggedItemField
            End Get
            Set(value As Object)
                If currentDraggedItemField IsNot value Then
                    currentDraggedItemField = value
                    MyBase.OnPropertyChanged("CurrentDraggedItem")
                End If
            End Set
        End Property
    End Class
    ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_8-vb
End Namespace

' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_4-vb
Namespace WpfApplication.SamplesCS.TreeView.HowToDragAndDropImplementBetweenTreeviewAndListboxHelpers

    Public Class ListBoxDragDropBehavior
        Private _associatedObject As Controls.ListBox
        ''' <summary>
        ''' object that will be associated with the ListBox instance that enables the behavior
        ''' </summary>
        Public Property AssociatedObject As Controls.ListBox
            Get
                Return _associatedObject
            End Get
            Set(value As Controls.ListBox)
                _associatedObject = value
            End Set
        End Property

        Private Shared instances As Dictionary(Of Controls.ListBox, ListBoxDragDropBehavior)

        Shared Sub New()
            instances = New Dictionary(Of Controls.ListBox, ListBoxDragDropBehavior)()
        End Sub

        Public Shared Function GetIsEnabled(obj As DependencyObject) As Boolean
            Return obj.GetValue(IsEnabledProperty)
        End Function

        Public Shared Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
            Dim behavior As ListBoxDragDropBehavior = GetAttachedBehavior(TryCast(obj, Controls.ListBox))

            behavior.AssociatedObject = TryCast(obj, Controls.ListBox)

            If value Then
                behavior.Initialize()
            Else
                behavior.CleanUp()
            End If
            obj.SetValue(IsEnabledProperty, value)
        End Sub

        ' Using a DependencyProperty as the backing store for IsEnabled state of the behavior
        Public Shared ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(ListBoxDragDropBehavior), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnIsEnabledPropertyChanged)))

        Public Shared Sub OnIsEnabledPropertyChanged(dependencyObject As DependencyObject, e As DependencyPropertyChangedEventArgs)
            SetIsEnabled(dependencyObject, e.NewValue)
        End Sub

        Private Shared Function GetAttachedBehavior(listBox As Controls.ListBox) As ListBoxDragDropBehavior
            If Not instances.ContainsKey(listBox) Then
                instances(listBox) = New ListBoxDragDropBehavior()
                instances(listBox).AssociatedObject = listBox
            End If

            Return instances(listBox)
        End Function

        'initializes the behavior by detaching from any existing DragDropManager event handlers and attaching new DragDropManager event handlers
        Protected Overridable Sub Initialize()
            UnsubscribeFromDragDropEvents()
            SubscribeToDragDropEvents()
        End Sub

        'cleans up after disabling the behavior by detaching from the DragDropManager event handlers
        Protected Overridable Sub CleanUp()
            UnsubscribeFromDragDropEvents()
        End Sub

        'attaching new DragDropManager event handlers
        Private Sub SubscribeToDragDropEvents()

        End Sub

        'unsubscribing from the DragDropManager event handlers
        Private Sub UnsubscribeFromDragDropEvents()

        End Sub
    End Class
    ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_4-vb

    Public Class ListBoxDragDropBehaviorFull
        Public Property AssociatedObject As Controls.ListBox

        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_6-vb
        'attaching new DragDropManager event handlers
        Private Sub SubscribeToDragDropEvents2()
            Call DragDropManager.AddDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize2))
            Call DragDropManager.AddGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback2))
            Call DragDropManager.AddDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop2))
            Call DragDropManager.AddDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted2))
            Call DragDropManager.AddDragOverHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver2))
        End Sub

        'unsubscribing from the DragDropManager event handlers
        Private Sub UnsubscribeFromDragDropEvents2()
            Call DragDropManager.RemoveDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize2))
            Call DragDropManager.RemoveGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback2))
            Call DragDropManager.RemoveDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop2))
            Call DragDropManager.RemoveDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted2))
            Call DragDropManager.RemoveDragOverHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDragOver2))

        End Sub
        Private Sub OnDragInitialize2(sender As Object, e As DragInitializeEventArgs)
        End Sub

        Private Sub OnGiveFeedback2(sender As Object, e As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
        End Sub

        Private Sub OnDragDropCompleted2(sender As Object, e As DragDropCompletedEventArgs)
        End Sub

        Private Sub OnDrop2(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
        End Sub

        Private Sub OnDragOver2(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_6-vb
    End Class

    Public Class ListBoxDragDropBehaviorHandlers1
        Public Property AssociatedObject As Controls.ListBox

        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_10-vb
        Private Sub OnDragInitialize(sender As Object, e As DragInitializeEventArgs)
            Dim details As DropIndicationDetails = New DropIndicationDetails()
            Dim listBoxItem = If(TryCast(e.OriginalSource, ListBoxItem), TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of ListBoxItem)())

            Dim item = If(listBoxItem IsNot Nothing, listBoxItem.DataContext, TryCast(sender, Controls.ListBox).SelectedItem)
            details.CurrentDraggedItem = item

            Dim dragPayload = DragDropPayloadManager.GeneratePayload(Nothing)

            dragPayload.SetData("DraggedData", item)
            dragPayload.SetData("DropDetails", details)

            e.Data = dragPayload

            e.DragVisual = New Telerik.Windows.Controls.DragVisual() With {
    .Content = details,
    .ContentTemplate = TryCast(AssociatedObject.Resources("DraggedItemTemplate"), DataTemplate)
}
            e.DragVisualOffset = e.RelativeStartPoint
            e.AllowedEffects = DragDropEffects.All
            e.Handled = True
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_10-vb
    End Class

    Public Class ListBoxDragDropBehaviorHandlers2
        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_12-vb
        Private Sub OnGiveFeedback(sender As Object, e As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            e.SetCursor(Cursors.Arrow)
            e.Handled = True
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_12-vb
    End Class

    Public Class ListBoxDragDropBehaviorHandlers3
        Public Property AssociatedObject As Controls.ListBox

        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_14-vb
        Private Sub OnDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options As TreeViewDragDropOptions = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options Is Nothing Then
                e.Effects = DragDropEffects.None
                e.Handled = True
                Return
            End If
            Dim draggedItem = options.DraggedItems.FirstOrDefault()
            Dim itemsType = TryCast(AssociatedObject.ItemsSource, IList).AsQueryable().ElementType


            If draggedItem.GetType() IsNot itemsType Then
                e.Effects = DragDropEffects.None
            Else
                TryCast(options.DragVisual, TreeViewDragVisual).IsDropPossible = True
                options.DropAction = DropAction.Move
                options.UpdateDragVisual()
            End If
            e.Handled = True
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_14-vb
    End Class

    Public Class ListBoxDragDropBehaviorHandlers4
        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_16-vb
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim options As TreeViewDragDropOptions = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, TreeViewDragDropOptions.Key), TreeViewDragDropOptions)
            If options Is Nothing Then Return
            Dim draggedItem = options.DraggedItems.FirstOrDefault()

            If draggedItem Is Nothing Then
                Return
            End If

            If e.Effects <> DragDropEffects.None Then
                Dim collection = TryCast(TryCast(sender, Controls.ListBox).ItemsSource, IList)
                collection.Add(draggedItem)
            End If

            e.Handled = True
        End Sub

        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            Dim draggedItem = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData")

            If e.Effects <> DragDropEffects.None Then
                Dim collection = TryCast(TryCast(sender, Controls.ListBox).ItemsSource, IList)
                collection.Remove(draggedItem)
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_16-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TreeView

    Public Partial Class HowToDragAndDropImplementBetweenTreeviewAndListbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub WireUpDropHandler()
            ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_18-vb
            Call DragDropManager.AddDropHandler(Me.allProductsView, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_18-vb
        End Sub

        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_20-vb
        Private destinationItems As IList = Nothing
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim data = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData")
            If data Is Nothing Then Return
            If e.Effects <> DragDropEffects.None Then
                Dim destinationItem = TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)()
                Dim dropDetails = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

                If destinationItems IsNot Nothing Then
                    Dim dropIndex = If(dropDetails.DropIndex >= destinationItems.Count, destinationItems.Count, If(dropDetails.DropIndex < 0, 0, dropDetails.DropIndex))
                    destinationItems.Insert(dropIndex, data)
                End If
            End If
        End Sub
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_20-vb

        ' >> radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_22-vb
        Private Sub OnItemDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim item = TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)()
            If item Is Nothing Then
                e.Effects = DragDropEffects.None
                e.Handled = True
                Return
            End If
            Dim position = GetPosition(item, e.GetPosition(item))
            If item.Level = 0 AndAlso position <> DropPosition.Inside Then
                e.Effects = DragDropEffects.None
                e.Handled = True
                Return
            End If
            Dim tree As RadTreeView = TryCast(sender, RadTreeView)
            Dim draggedData = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedData")
            Dim dropDetails = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

            If draggedData Is Nothing AndAlso dropDetails Is Nothing Then
                Return
            End If
            If position <> DropPosition.Inside Then
                e.Effects = DragDropEffects.All

                destinationItems = If(item.Level > 0, CType(item.ParentItem.ItemsSource, IList), CType(tree.ItemsSource, IList))
                Dim index = destinationItems.IndexOf(item.Item)
                dropDetails.DropIndex = If(position = DropPosition.Before, index, index + 1)
            Else
                destinationItems = CType(item.ItemsSource, IList)
                Dim index = 0

                If destinationItems Is Nothing Then
                    e.Effects = DragDropEffects.None
                Else
                    e.Effects = DragDropEffects.All
                    dropDetails.DropIndex = index
                End If
            End If

            dropDetails.CurrentDraggedOverItem = item.Item
            dropDetails.CurrentDropPosition = position

            e.Handled = True
        End Sub

        Private Function GetPosition(item As RadTreeViewItem, point As Point) As DropPosition
            Dim treeViewItemHeight As Double = 24
            If point.Y < treeViewItemHeight / 4 Then
                Return DropPosition.Before
            ElseIf point.Y > treeViewItemHeight * 3 / 4 Then
                Return DropPosition.After
            End If

            Return DropPosition.Inside
        End Function
        ' << radtreeview-how-to-drag-and-drop-implement-between-treeview-and-listbox-block_22-vb

    End Class
End Namespace
