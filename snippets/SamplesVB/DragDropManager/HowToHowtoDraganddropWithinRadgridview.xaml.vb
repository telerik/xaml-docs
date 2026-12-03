Imports Telerik.Windows.Controls
Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.DragDrop
Imports System.Windows.Input
Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Controls
Imports System.Windows.Shapes
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class MainWindow
        Inherits Window
        Public Sub New()
            ' >> dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_5-vb

            Me.radGridView.ItemsSource = MessageViewModel.Generate()
            RowReorderBehavior.SetIsEnabled(Me.radGridView, True)

            ' << dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_5-vb
        End Sub
        Public Enum DropPosition
            Before
            After
            Inside
        End Enum

        ' >> dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_1-vb
        Public Class MessageViewModel
            Public Shared Function Generate() As IList
                Dim data As IList = New ObservableCollection(Of MessageViewModel)()
                data.Add(New MessageViewModel("tom@hanna-barbera.com", "Cats are cool", 100))
                data.Add(New MessageViewModel("jerry@hanna-barbera.com", "Mice are cool", 100))
                data.Add(New MessageViewModel("spike@hanna-barbera.com", "Dogs are cool", 100))
                data.Add(New MessageViewModel("jerry2@hanna-barbera.com", "2Mice are cool", 200))
                data.Add(New MessageViewModel("spike2@hanna-barbera.com", "2Dogs are cool", 200))
                data.Add(New MessageViewModel("jerry3@hanna-barbera.com", "3Mice are cool", 300))
                data.Add(New MessageViewModel("spike3@hanna-barbera.com", "3Dogs are cool", 300))
                data.Add(New MessageViewModel("spike3@hanna-barbera.com", "3Dogs are cool", 300))
                data.Add(New MessageViewModel("spike3@hanna-barbera.com", "3Dogs are cool", 300))
                Return data
            End Function
            Public Sub New(sender As String, subject As String, size As Integer)
                Me.Sender = sender
                Me.Subject = subject
                Me.Size = size
            End Sub
            Public Property Subject As String
            Public Property Sender As String
            Public Property Size As Integer
            Public Overrides Function ToString() As String
                Return Sender
            End Function
        End Class
        ' << dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_1-vb

        ' >> dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_3-vb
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
        ' << dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_3-vb

        ' >> dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_4-vb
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
                RemoveHandler AssociatedObject.RowUnloaded, AddressOf AssociatedObject_RowUnloaded
                AddHandler AssociatedObject.RowUnloaded, AddressOf AssociatedObject_RowUnloaded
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

            Private Sub AssociatedObject_RowUnloaded(sender As Object, e As RowUnloadedEventArgs)
                If TypeOf e.Row Is GridViewRow Then
                    Call DragDropManager.RemoveDragOverHandler(e.Row, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnRowDragOver))
                End If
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

                    Dim dragPayload = Telerik.Windows.DragDrop.DragDropPayloadManager.GeneratePayload(Nothing)

                    dragPayload.SetData("DraggedItem", item)
                    dragPayload.SetData("DropDetails", details)

                    e.Data = dragPayload

                    e.DragVisual = New Telerik.Windows.DragDrop.DragVisual() With {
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
        ' << dragdropmanager-how-to-howto-draganddrop-within-radgridview-block_4-vb



    End Class
End Namespace
