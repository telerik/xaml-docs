Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.DragDrop
Imports DragVisual = Telerik.Windows.DragDrop.DragVisual
Imports System.Windows.Input
Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Controls
Imports System.Windows.Shapes
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DragDropManagerCode.BehaviorsGridviewandtreeviewNs
    Public Enum DropPosition
        Before
        After
        Inside
    End Enum

    ' >> dragdropmanager-behaviors-gridviewandtreeview-example_1_creating_viewmodels-vb
    Public Class Product
        Public Property Name As String
        Public Property Description As String
        Public Property UnitPrice As Decimal
    End Class
    Public Class Category
        Public Sub New()
            Items = New ObservableCollection(Of Product)()
        End Sub
        Public Property Name As String
        Public Property Items As IList
    End Class
    Public Class MainViewModel
        Private rnd As Random = New Random()
        Public Property Products As ObservableCollection(Of Product)
        Public Property Categories As ObservableCollection(Of Category)

        Public Sub New()
            Categories = New ObservableCollection(Of Category)()
            Products = New ObservableCollection(Of Product)()
            GetData()
        End Sub

        Private Sub GetData()
            Dim latest As Category = New Category()
            latest.Name = "Latest Additions"
            latest.Items.Add(New Product() With {
                .Name = "Latest Product 1",
                .Description = "Desc 1",
                .UnitPrice = 999
            })
            latest.Items.Add(New Product() With {
                .Name = "Latest Product 2",
                .Description = "Desc 2",
                .UnitPrice = 666
            })

            Dim highestRated As Category = New Category()
            highestRated.Name = "Highest Rated"
            highestRated.Items.Add(New Product() With {
                .Name = "Highest Rated 1",
                .Description = "Desc 1",
                .UnitPrice = 2000
            })
            highestRated.Items.Add(New Product() With {
                .Name = "Highest Rated 2",
                .Description = "Desc 2",
                .UnitPrice = 1999
            })

            Categories.Add(latest)
            Categories.Add(highestRated)

            For i = 0 To 9
                Dim product As Product = New Product()
                product.Name = "Product " & i.ToString()
                product.Description = "Some Desc"
                product.UnitPrice = rnd.Next(10, 99)
                Products.Add(product)
            Next
        End Sub
    End Class
    Public Class DropIndicationDetails
        Inherits ViewModelBase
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
    ' << dragdropmanager-behaviors-gridviewandtreeview-example_1_creating_viewmodels-vb

    Public Partial Class MainWindow
        Inherits Window
        ' >> dragdropmanager-behaviors-gridviewandtreeview-example_3_setting_datacontext-vb
        Public Sub New()
            Me.InitializeComponent()
            DataContext = New MainViewModel()
        End Sub
        ' << dragdropmanager-behaviors-gridviewandtreeview-example_3_setting_datacontext-vb
    End Class

    ' >> dragdropmanager-behaviors-gridviewandtreeview-example_5_creating_custom_attached_property_for_radgridview-vb
    Public Class GridViewDragDropBehavior
        Private Const DropPositionFeedbackElementName As String = "DragBetweenItemsFeedback"
        Private dropPositionFeedbackPresenter As ContentPresenter
        Private dropPositionFeedbackPresenterHost As Grid

        Private _associatedObject As RadGridView

        ''' <summary>  
        ''' AssociatedObject Property  
        ''' </summary>  
        Public Property AssociatedObject As RadGridView
            Get
                Return _associatedObject
            End Get
            Set(value As RadGridView)
                _associatedObject = value
            End Set
        End Property

        Private Shared instances As Dictionary(Of RadGridView, GridViewDragDropBehavior)

        Shared Sub New()
            instances = New Dictionary(Of RadGridView, GridViewDragDropBehavior)()
        End Sub

        Public Shared Function GetIsEnabled(obj As DependencyObject) As Boolean
            Return obj.GetValue(IsEnabledProperty)
        End Function

        Public Shared Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
            Dim behavior As GridViewDragDropBehavior = GetAttachedBehavior(TryCast(obj, RadGridView))

            behavior.AssociatedObject = TryCast(obj, RadGridView)

            If value Then
                behavior.Initialize()
            Else
                behavior.CleanUp()
            End If
            obj.SetValue(IsEnabledProperty, value)
        End Sub

        ' Using a DependencyProperty as the backing store for IsEnabled.  This enables animation, styling, binding, etc...  
        Public Shared ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(GridViewDragDropBehavior), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnIsEnabledPropertyChanged)))

        Public Shared Sub OnIsEnabledPropertyChanged(dependencyObject As DependencyObject, e As DependencyPropertyChangedEventArgs)
            SetIsEnabled(dependencyObject, e.NewValue)
        End Sub

        Private Shared Function GetAttachedBehavior(gridview As RadGridView) As GridViewDragDropBehavior
            If Not instances.ContainsKey(gridview) Then
                instances(gridview) = New GridViewDragDropBehavior()
                instances(gridview).AssociatedObject = gridview
            End If

            Return instances(gridview)
        End Function

        Public Sub New()

        End Sub

        Protected Overridable Sub Initialize()
            RemoveHandler AssociatedObject.RowLoaded, AddressOf AssociatedObject_RowLoaded
            AddHandler AssociatedObject.RowLoaded, AddressOf AssociatedObject_RowLoaded
            UnsubscribeFromDragDropEvents()
            SubscribeToDragDropEvents()

            AssociatedObject.Dispatcher.BeginInvoke(CType((Sub()
                                                               dropPositionFeedbackPresenter = New ContentPresenter()
                                                               dropPositionFeedbackPresenter.Name = DropPositionFeedbackElementName
                                                               dropPositionFeedbackPresenter.HorizontalAlignment = HorizontalAlignment.Left
                                                               dropPositionFeedbackPresenter.VerticalAlignment = VerticalAlignment.Top
                                                               dropPositionFeedbackPresenter.RenderTransformOrigin = New Point(0.5, 0.5)

                                                               AttachDropPositionFeedback()
                                                           End Sub), Action))
        End Sub

        Protected Overridable Sub CleanUp()
            RemoveHandler AssociatedObject.RowLoaded, AddressOf AssociatedObject_RowLoaded
            UnsubscribeFromDragDropEvents()
            DetachDropPositionFeedback()
        End Sub

        Private Sub AssociatedObject_RowLoaded(sender As Object, e As RowLoadedEventArgs)
            If TypeOf e.Row Is GridViewHeaderRow OrElse TypeOf e.Row Is GridViewNewRow OrElse TypeOf e.Row Is GridViewFooterRow Then Return

            Dim row As GridViewRow = TryCast(e.Row, GridViewRow)
            InitializeRowDragAndDrop(row)
        End Sub

        Private Sub InitializeRowDragAndDrop(row As GridViewRow)
            If row Is Nothing Then Return

            Call DragDropManager.RemoveDragOverHandler(row, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnRowDragOver))
            Call DragDropManager.AddDragOverHandler(row, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnRowDragOver))
        End Sub

        Private Sub SubscribeToDragDropEvents()
            Call DragDropManager.AddDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            Call DragDropManager.AddGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))
            Call DragDropManager.AddDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            Call DragDropManager.AddDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
        End Sub

        Private Sub UnsubscribeFromDragDropEvents()
            Call DragDropManager.RemoveDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            Call DragDropManager.RemoveGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))
            Call DragDropManager.RemoveDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            Call DragDropManager.RemoveDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
        End Sub

        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            HideDropPositionFeedbackPresenter()
            If e.Effects <> DragDropEffects.None Then
                Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")
                AssociatedObject.Items.Remove(data)
            End If
        End Sub

        Private Sub OnDragInitialize(sender As Object, e As DragInitializeEventArgs)
            Dim sourceRow = If(TryCast(e.OriginalSource, GridViewRow), TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of GridViewRow)())
            If sourceRow IsNot Nothing AndAlso Not Equals(sourceRow.Name, "PART_RowResizer") Then
                Dim details As DropIndicationDetails = New DropIndicationDetails()
                Dim item = sourceRow.Item
                details.CurrentDraggedItem = item

                Dim dragPayload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(Nothing)

                dragPayload.SetData("DraggedItem", item)
                dragPayload.SetData("DropDetails", details)

                e.Data = dragPayload

                e.DragVisual = New DragVisual() With {
    .Content = details,
    .ContentTemplate = TryCast(AssociatedObject.Resources("DraggedItemTemplate"), DataTemplate)
}
                e.DragVisualOffset = e.RelativeStartPoint
                e.AllowedEffects = DragDropEffects.All
            End If
        End Sub

        Private Sub OnGiveFeedback(sender As Object, e As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            e.SetCursor(Cursors.Arrow)
            e.Handled = True
        End Sub

        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim draggedItem = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")
            Dim details = TryCast(Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

            If details Is Nothing OrElse draggedItem Is Nothing Then
                Return
            End If

            If e.Effects = DragDropEffects.Move OrElse e.Effects = DragDropEffects.All Then
                TryCast(TryCast(sender, RadGridView).ItemsSource, IList).Remove(draggedItem)
            End If

            If e.Effects <> DragDropEffects.None Then
                Dim collection = TryCast(TryCast(sender, RadGridView).ItemsSource, IList)
                Dim index = If(details.DropIndex < 0, 0, details.DropIndex)
                index = If(details.DropIndex > collection.Count - 1, collection.Count, index)

                collection.Insert(index, draggedItem)
            End If

            HideDropPositionFeedbackPresenter()
        End Sub

        Private Sub OnRowDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim row = TryCast(sender, GridViewRow)
            Dim details = TryCast(Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

            If details Is Nothing OrElse row Is Nothing Then
                Return
            End If

            details.CurrentDraggedOverItem = row.DataContext

            If details.CurrentDraggedItem Is details.CurrentDraggedOverItem Then
                e.Effects = DragDropEffects.None
                e.Handled = True
                Return
            End If

            details.CurrentDropPosition = GetDropPositionFromPoint(e.GetPosition(row), row)
            Dim dropIndex As Integer = TryCast(AssociatedObject.Items, IList).IndexOf(row.DataContext)
            Dim draggedItemIdex As Integer = TryCast(AssociatedObject.Items, IList).IndexOf(Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem"))

            If dropIndex >= row.GridViewDataControl.Items.Count - 1 AndAlso details.CurrentDropPosition = DropPosition.After Then
                details.DropIndex = dropIndex
                ShowDropPositionFeedbackPresenter(AssociatedObject, row, details.CurrentDropPosition)
                Return
            End If

            dropIndex = If(draggedItemIdex > dropIndex, dropIndex, dropIndex - 1)
            details.DropIndex = If(details.CurrentDropPosition = DropPosition.Before, dropIndex, dropIndex + 1)

            ShowDropPositionFeedbackPresenter(AssociatedObject, row, details.CurrentDropPosition)
        End Sub

        Public Overridable Function GetDropPositionFromPoint(absoluteMousePosition As Point, row As GridViewRow) As DropPosition
            If row IsNot Nothing Then
                Return If(absoluteMousePosition.Y < row.ActualHeight / 2, DropPosition.Before, DropPosition.After)
            End If

            Return DropPosition.Inside
        End Function

        Private Function IsDropPositionFeedbackAvailable() As Boolean
            Return dropPositionFeedbackPresenterHost IsNot Nothing AndAlso dropPositionFeedbackPresenter IsNot Nothing
        End Function

        Private Sub ShowDropPositionFeedbackPresenter(gridView As GridViewDataControl, row As GridViewRow, lastRowDropPosition As DropPosition)
            If Not IsDropPositionFeedbackAvailable() Then Return
            Dim yOffset = GetDropPositionFeedbackOffset(row, lastRowDropPosition)
            dropPositionFeedbackPresenter.Visibility = Visibility.Visible
            dropPositionFeedbackPresenter.Width = row.ActualWidth
            dropPositionFeedbackPresenter.RenderTransform = New TranslateTransform() With {
    .Y = yOffset
}
        End Sub

        Private Sub HideDropPositionFeedbackPresenter()
            dropPositionFeedbackPresenter.RenderTransform = New TranslateTransform() With {
    .X = 0,
    .Y = 0
}
            dropPositionFeedbackPresenter.Visibility = Visibility.Collapsed

        End Sub

        Private Function GetDropPositionFeedbackOffset(row As GridViewRow, dropPosition As DropPosition) As Double
            Dim yOffset = row.TransformToVisual(dropPositionFeedbackPresenterHost).Transform(New Point(0, 0)).Y
            If dropPosition = DropPosition.After Then yOffset += row.ActualHeight
            yOffset -= dropPositionFeedbackPresenter.ActualHeight / 2.0
            Return yOffset
        End Function

        Private Sub DetachDropPositionFeedback()
            If IsDropPositionFeedbackAvailable() Then
                dropPositionFeedbackPresenterHost.Children.Remove(dropPositionFeedbackPresenter)
                dropPositionFeedbackPresenter = Nothing
            End If
        End Sub

        Private Sub AttachDropPositionFeedback()
            dropPositionFeedbackPresenterHost = AssociatedObject.ParentOfType(Of Grid)()

            If dropPositionFeedbackPresenterHost IsNot Nothing Then
                dropPositionFeedbackPresenter.Content = CreateDefaultDropPositionFeedback()
                If dropPositionFeedbackPresenterHost IsNot Nothing AndAlso dropPositionFeedbackPresenterHost.FindName(dropPositionFeedbackPresenter.Name) Is Nothing Then
                    dropPositionFeedbackPresenterHost.Children.Add(dropPositionFeedbackPresenter)
                End If
            End If
            HideDropPositionFeedbackPresenter()
        End Sub

        Private Shared Function CreateDefaultDropPositionFeedback() As UIElement
            Dim grid As Grid = New Grid() With {
    .Height = 8,
    .HorizontalAlignment = HorizontalAlignment.Stretch,
    .IsHitTestVisible = False,
    .VerticalAlignment = VerticalAlignment.Stretch
}
            grid.ColumnDefinitions.Add(New ColumnDefinition() With {
    .Width = New GridLength(8)
})
            grid.ColumnDefinitions.Add(New ColumnDefinition())
            Dim ellipse As Ellipse = New Ellipse() With {
    .Stroke = New SolidColorBrush(Colors.Orange),
    .StrokeThickness = 2,
    .Fill = New SolidColorBrush(Colors.Orange),
    .HorizontalAlignment = HorizontalAlignment.Stretch,
    .VerticalAlignment = VerticalAlignment.Stretch,
    .Width = 8,
    .Height = 8
}
            Dim rectangle As Rectangle = New Rectangle() With {
    .Fill = New SolidColorBrush(Colors.Orange),
    .RadiusX = 2,
    .RadiusY = 2,
    .VerticalAlignment = VerticalAlignment.Stretch,
    .HorizontalAlignment = HorizontalAlignment.Stretch,
    .Height = 2
}
            Grid.SetColumn(ellipse, 0)
            Grid.SetColumn(rectangle, 1)
            grid.Children.Add(ellipse)
            grid.Children.Add(rectangle)

            Panel.SetZIndex(grid, 10000)

            Return grid
        End Function
    End Class
    ' << dragdropmanager-behaviors-gridviewandtreeview-example_5_creating_custom_attached_property_for_radgridview-vb

    ' >> dragdropmanager-behaviors-gridviewandtreeview-example_6_creating_custom_attached_property_for_radtreeview-vb
    Public Class TreeViewDragDropBehavior
        Public Property TreeViewItemHeight As Double
        Private isTreeSource As Boolean = False

        Private _associatedObject As RadTreeView
        Public Property AssociatedObject As RadTreeView
            Get
                Return _associatedObject
            End Get
            Set(value As RadTreeView)
                _associatedObject = value
            End Set
        End Property

        Private Shared instances As Dictionary(Of RadTreeView, TreeViewDragDropBehavior)

        Shared Sub New()
            instances = New Dictionary(Of RadTreeView, TreeViewDragDropBehavior)()
        End Sub

        Public Shared Function GetIsEnabled(obj As DependencyObject) As Boolean
            Return obj.GetValue(IsEnabledProperty)
        End Function

        Public Shared Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
            Dim behavior As TreeViewDragDropBehavior = GetAttachedBehavior(TryCast(obj, RadTreeView))

            behavior.AssociatedObject = TryCast(obj, RadTreeView)

            If value Then
                behavior.Initialize()
            Else
                behavior.CleanUp()
            End If
            obj.SetValue(IsEnabledProperty, value)
        End Sub

        ' Using a DependencyProperty as the backing store for IsEnabled.  This enables animation, styling, binding, etc...
        Public Shared ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(TreeViewDragDropBehavior), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnIsEnabledPropertyChanged)))

        Public Shared Sub OnIsEnabledPropertyChanged(dependencyObject As DependencyObject, e As DependencyPropertyChangedEventArgs)
            SetIsEnabled(dependencyObject, e.NewValue)
        End Sub

        Private Shared Function GetAttachedBehavior(gridview As RadTreeView) As TreeViewDragDropBehavior
            If Not instances.ContainsKey(gridview) Then
                instances(gridview) = New TreeViewDragDropBehavior With {
    .AssociatedObject = gridview
}
            End If

            Return instances(gridview)
        End Function

        Protected Overridable Sub Initialize()
            Call DragDropManager.AddDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            Call DragDropManager.AddGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))
            Call DragDropManager.AddDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
            Call DragDropManager.AddDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
            TreeViewItemHeight = 24.0

            AddHandler AssociatedObject.ItemPrepared, AddressOf AssociatedObject_ItemPrepared
        End Sub

        Protected Overridable Sub CleanUp()
            Call DragDropManager.RemoveDragInitializeHandler(AssociatedObject, New DragInitializeEventHandler(AddressOf OnDragInitialize))
            Call DragDropManager.RemoveGiveFeedbackHandler(AssociatedObject, New Telerik.Windows.DragDrop.GiveFeedbackEventHandler(AddressOf OnGiveFeedback))
            Call DragDropManager.RemoveDragDropCompletedHandler(AssociatedObject, New DragDropCompletedEventHandler(AddressOf OnDragDropCompleted))
            Call DragDropManager.RemoveDropHandler(AssociatedObject, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnDrop))
        End Sub

        Private Sub AssociatedObject_ItemPrepared(sender As Object, e As RadTreeViewItemPreparedEventArgs)
            Call DragDropManager.RemoveDragOverHandler(e.PreparedItem, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnItemDragOver))
            Call DragDropManager.AddDragOverHandler(e.PreparedItem, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnItemDragOver))
        End Sub

        Private sourceItems As IList = Nothing
        Private destinationItems As IList = Nothing
        Private sourceItem As Object = Nothing

        Private Sub OnDragInitialize(sender As Object, e As DragInitializeEventArgs)
            Dim treeViewItem As RadTreeViewItem = If(TryCast(e.OriginalSource, RadTreeViewItem), TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)())
            Dim data As Object = If(treeViewItem IsNot Nothing, treeViewItem.Item, TryCast(sender, RadTreeView).SelectedItem)
            Dim payload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(Nothing)
            Dim dropDetails As DropIndicationDetails = New DropIndicationDetails With {
    .CurrentDraggedItem = data
}
            Dim visual As DragVisual = New DragVisual() With {
    .Content = dropDetails,
    .ContentTemplate = TryCast(AssociatedObject.Resources("ItemDragTemplate"), DataTemplate)
}
            payload.SetData("DraggedItem", data)
            payload.SetData("DropDetails", dropDetails)
            e.DragVisual = visual
            e.DragVisualOffset = e.RelativeStartPoint
            e.Data = payload
            e.AllowedEffects = DragDropEffects.All
            Dim sourceItem As FrameworkElement = If(TryCast(e.OriginalSource, RadTreeViewItem), TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)())
            If sourceItem Is Nothing Then
                sourceItems = CType(AssociatedObject.ItemsSource, IList)
            Else
                sourceItems = If(TryCast(sourceItem, RadTreeViewItem).ParentItem IsNot Nothing, CType(TryCast(sourceItem, RadTreeViewItem).ParentItem.ItemsSource, IList), CType(AssociatedObject.ItemsSource, IList))
            End If
            Me.sourceItem = sourceItem.DataContext
            destinationItems = TryCast(AssociatedObject.ItemsSource, IList)
            isTreeSource = True
        End Sub

        Private Sub OnGiveFeedback(sender As Object, e As Telerik.Windows.DragDrop.GiveFeedbackEventArgs)
            e.SetCursor(Cursors.Arrow)
            e.Handled = True
        End Sub

        Private Sub OnDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            If e.Effects <> DragDropEffects.None AndAlso isTreeSource Then
                Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")
                sourceItems.Remove(data)
            End If
        End Sub
        Private Sub OnDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            If isTreeSource Then
                Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")

                sourceItems.Remove(data)
            End If
            If e.Effects <> DragDropEffects.None Then
                Dim destinationItem As RadTreeViewItem = TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)()
                Dim dropDetails As DropIndicationDetails = TryCast(Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)
                Dim data = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")

                If destinationItems IsNot Nothing Then
                    Dim dropIndex = If(dropDetails.DropIndex >= destinationItems.Count, destinationItems.Count, If(dropDetails.DropIndex < 0, 0, dropDetails.DropIndex))

                    destinationItems.Insert(dropIndex, data)
                End If
            End If
            Dim source = AssociatedObject.ItemsSource
            AssociatedObject.ItemsSource = Nothing
            AssociatedObject.ItemsSource = source
            If isTreeSource Then
                isTreeSource = False
                sourceItem = Nothing
                sourceItems = Nothing
                destinationItems = Nothing
            End If
        End Sub

        Private Sub OnItemDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            Dim draggedData = Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")
            Dim dropDetails As DropIndicationDetails = TryCast(Telerik.Windows.DragDrop.DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)
            Dim item As RadTreeViewItem = TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of RadTreeViewItem)()

            Dim position = GetPosition(item, e.GetPosition(item))
            If position <> DropPosition.Inside Then
                e.Effects = DragDropEffects.All
                destinationItems = If(item.Level > 0, CType(item.ParentItem.ItemsSource, IList), CType(AssociatedObject.ItemsSource, IList))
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
            If isTreeSource AndAlso IsChildOfSource(item) Then
                e.Effects = DragDropEffects.None
            End If
            e.Handled = True
        End Sub

        Private Function IsChildOfSource(item As FrameworkElement) As Boolean
            Dim currentItem = item

            While currentItem IsNot Nothing
                If TryCast(currentItem, RadTreeViewItem).Item Is sourceItem Then
                    Return True
                End If

                currentItem = currentItem.ParentOfType(Of RadTreeViewItem)()
            End While
            Return False
        End Function

        Private Function GetPosition(item As RadTreeViewItem, point As Point) As DropPosition
            If point.Y < TreeViewItemHeight / 4 Then
                Return DropPosition.Before
            ElseIf point.Y > TreeViewItemHeight * 3 / 4 Then
                Return DropPosition.After
            End If
            Return DropPosition.Inside
        End Function
    End Class
    ' << dragdropmanager-behaviors-gridviewandtreeview-example_6_creating_custom_attached_property_for_radtreeview-vb

End Namespace
