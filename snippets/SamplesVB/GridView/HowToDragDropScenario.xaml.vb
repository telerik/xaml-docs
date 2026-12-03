Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.DragDrop
Imports System.Windows.Controls
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Shapes

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToDragDropScenario
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-drag-drop-scenario-example_1_implementing_an_attached_behavior_for_the_drag_and_drop_operations-vb
        Public Class RowReorderBehavior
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

            Private Shared instances As Dictionary(Of RadGridView, RowReorderBehavior)

            Shared Sub New()
                instances = New Dictionary(Of RadGridView, RowReorderBehavior)()
            End Sub

            Public Shared Function GetIsEnabled(obj As DependencyObject) As Boolean
                Return obj.GetValue(IsEnabledProperty)
            End Function

            Public Shared Sub SetIsEnabled(obj As DependencyObject, value As Boolean)
                Dim behavior As RowReorderBehavior = GetAttachedBehavior(TryCast(obj, RadGridView))

                behavior.AssociatedObject = TryCast(obj, RadGridView)

                If value Then
                    behavior.Initialize()
                Else
                    behavior.CleanUp()
                End If
                obj.SetValue(IsEnabledProperty, value)
            End Sub

            ' Using a DependencyProperty as the backing store for IsEnabled.  This enables animation, styling, binding, etc...
            Public Shared ReadOnly IsEnabledProperty As DependencyProperty = DependencyProperty.RegisterAttached("IsEnabled", GetType(Boolean), GetType(RowReorderBehavior), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnIsEnabledPropertyChanged)))

            Public Shared Sub OnIsEnabledPropertyChanged(dependencyObject As DependencyObject, e As DependencyPropertyChangedEventArgs)
                SetIsEnabled(dependencyObject, e.NewValue)
            End Sub

            Private Shared Function GetAttachedBehavior(gridview As RadGridView) As RowReorderBehavior
                If Not instances.ContainsKey(gridview) Then
                    instances(gridview) = New RowReorderBehavior()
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
            End Sub

            Private Sub OnDragInitialize(sender As Object, e As DragInitializeEventArgs)
                Dim sourceRow = If(TryCast(e.OriginalSource, GridViewRow), TryCast(e.OriginalSource, FrameworkElement).ParentOfType(Of GridViewRow)())
                If sourceRow IsNot Nothing AndAlso Not Equals(sourceRow.Name, "PART_RowResizer") Then
                    Dim details As DropIndicationDetails = New DropIndicationDetails()
                    Dim item = sourceRow.Item
                    details.CurrentDraggedItem = item

                    Dim dragPayload = DragDropPayloadManager.GeneratePayload(Nothing)

                    dragPayload.SetData("DraggedItem", item)
                    dragPayload.SetData("DropDetails", details)

                    e.Data = dragPayload

                    e.DragVisual = New Telerik.Windows.Controls.DragVisual() With {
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
                Dim draggedItem = DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem")
                Dim details = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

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
                Dim details = TryCast(DragDropPayloadManager.GetDataFromObject(e.Data, "DropDetails"), DropIndicationDetails)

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
                Dim draggedItemIdex As Integer = TryCast(AssociatedObject.Items, IList).IndexOf(DragDropPayloadManager.GetDataFromObject(e.Data, "DraggedItem"))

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
        ' << radgridview-how-to-drag-drop-scenario-example_1_implementing_an_attached_behavior_for_the_drag_and_drop_operations-vb

        Public Class DropIndicationDetails
            Private _DropIndex As Integer, _CurrentDropPosition As Telerik.Windows.Controls.DropPosition, _CurrentDraggedOverItem As Object, _CurrentDraggedItem As Object

            Public Property DropIndex As Integer
                Get
                    Return _DropIndex
                End Get
                Friend Set(value As Integer)
                    _DropIndex = value
                End Set
            End Property

            Public Property CurrentDropPosition As DropPosition
                Get
                    Return _CurrentDropPosition
                End Get
                Friend Set(value As DropPosition)
                    _CurrentDropPosition = value
                End Set
            End Property

            Public Property CurrentDraggedOverItem As Object
                Get
                    Return _CurrentDraggedOverItem
                End Get
                Friend Set(value As Object)
                    _CurrentDraggedOverItem = value
                End Set
            End Property

            Public Property CurrentDraggedItem As Object
                Get
                    Return _CurrentDraggedItem
                End Get
                Friend Set(value As Object)
                    _CurrentDraggedItem = value
                End Set
            End Property
        End Class
    End Class
End Namespace
