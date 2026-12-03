Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports System.ComponentModel
Imports System.Windows.Data
Imports System

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomizeDragging
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-customize-dragging-block_2-vb
        Public Class MyDragging_Simple
            Inherits DraggingService
            Public Sub New(graph As RadDiagram)
                MyBase.New(TryCast(graph, IGraphInternal))

            End Sub
        End Class
        ' << raddiagram-howto-customize-dragging-block_2-vb

        ' >> raddiagram-howto-customize-dragging-block_3-vb
        Public Class MyDragging
            Inherits DraggingService
            Implements INotifyPropertyChanged
            Private isRestrictedToBoundsField As Boolean
            Private isOnField As Boolean
            Private useRotationBoundsField As Boolean

            Public Sub New(graph As RadDiagram)
                MyBase.New(TryCast(graph, IGraphInternal))
                'initialize the properties of the service
                DragAllowedArea = Rect.Empty
                IsOn = True
                UseRotationBounds = True
            End Sub

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Property DragAllowedArea As Rect
            Public Property IsRestrictedToBounds As Boolean
                Get
                    Return isRestrictedToBoundsField
                End Get
                Set(value As Boolean)
                    If isRestrictedToBoundsField <> value Then
                        isRestrictedToBoundsField = value
                        OnPropertyChanged("IsRestrictedToBounds")
                    End If
                End Set
            End Property
            Public Property UseRotationBounds As Boolean
                Get
                    Return useRotationBoundsField
                End Get
                Set(value As Boolean)
                    If useRotationBoundsField <> value Then
                        useRotationBoundsField = value
                        OnPropertyChanged("UseRotationBounds")
                    End If
                End Set
            End Property
            Public Property IsOn As Boolean
                Get
                    Return isOnField
                End Get
                Set(value As Boolean)
                    If isOnField <> value Then
                        isOnField = value
                        OnPropertyChanged("IsOn")
                    End If
                End Set
            End Property

            Private Sub OnPropertyChanged(name As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
            End Sub
        End Class
        ' << raddiagram-howto-customize-dragging-block_3-vb

        Friend Class WrapperClass3332323
            Public Class MyDragging
                Inherits DraggingService
                Private isRestrictedToBoundsField As Boolean
                Private isOnField As Boolean
                Private useRotationBoundsField As Boolean


                Public Event PropertyChanged As PropertyChangedEventHandler

                Public Property DragAllowedArea As Rect
                Public Property IsRestrictedToBounds As Boolean
                    Get
                        Return isRestrictedToBoundsField
                    End Get
                    Set(value As Boolean)
                        If isRestrictedToBoundsField <> value Then
                            isRestrictedToBoundsField = value
                            OnPropertyChanged("IsRestrictedToBounds")
                        End If
                    End Set
                End Property
                Public Property UseRotationBounds As Boolean
                    Get
                        Return useRotationBoundsField
                    End Get
                    Set(value As Boolean)
                        If useRotationBoundsField <> value Then
                            useRotationBoundsField = value
                            OnPropertyChanged("UseRotationBounds")
                        End If
                    End Set
                End Property
                Public Property IsOn As Boolean
                    Get
                        Return isOnField
                    End Get
                    Set(value As Boolean)
                        If isOnField <> value Then
                            isOnField = value
                            OnPropertyChanged("IsOn")
                        End If
                    End Set
                End Property

                Public ReadOnly Property UseRotaitonBounds As Boolean

                Private Sub OnPropertyChanged(name As String)
                    RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
                End Sub

                ' >> raddiagram-howto-customize-dragging-block_4-vb
                Public Overrides Sub Drag(newPoint As Point)
                    Dim dragPoint = newPoint
                    'if the mouse position during a drag operation should be restricted within the DragAllowedArea
                    If DragAllowedArea <> Rect.Empty AndAlso Not DragAllowedArea.Contains(newPoint) Then
                        'calculate the proper position of the dragPoint
                        Dim X = dragPoint.X
                        Dim Y = dragPoint.Y
                        If X > DragAllowedArea.Right Then
                            X = DragAllowedArea.Right
                        ElseIf X < DragAllowedArea.Left Then
                            X = DragAllowedArea.Left
                        End If

                        If Y > DragAllowedArea.Bottom Then
                            Y = DragAllowedArea.Bottom
                        ElseIf Y < DragAllowedArea.Top Then
                            Y = DragAllowedArea.Top
                        End If

                        dragPoint = New Point(X, Y)
                    End If
                End Sub
                ' << raddiagram-howto-customize-dragging-block_4-vb

                ' >> raddiagram-howto-customize-dragging-block_5-vb
                Private ReadOnly diagram As RadDiagram

                'this method gets the bounds of the selected DiagramItems 
                Private Function GetSelectionBounds() As Rect
                    If UseRotaitonBounds Then
                        'find the selection bounds after a rotation
                        Dim result = Rect.Empty
                        For Each item In diagram.SelectedItems
                            Dim container = diagram.ContainerGenerator.ContainerFromItem(item)
                            Dim shape = TryCast(item, IShape)
                            If shape IsNot Nothing Then
                                result.Union(shape.ActualBounds)
                            Else
                                result.Union(container.Bounds)
                            End If
                        Next

                        Return result
                    Else
                        'or get the default selection bounds
                        Return diagram.SelectionBounds
                    End If
                End Function
                ' << raddiagram-howto-customize-dragging-block_5-vb

                ' >> raddiagram-howto-customize-dragging-block_6-vb
                Public Sub New(graph As RadDiagram)
                    MyBase.New(TryCast(graph, IGraphInternal))
                    diagram = graph

                    DragAllowedArea = Rect.Empty
                    IsOn = True
                    UseRotaitonBounds = True
                End Sub
                ' << raddiagram-howto-customize-dragging-block_6-vb


            End Class
            Friend Class WrapClass
                Friend Class MyDragging
                    Inherits DraggingService
                    Private isRestrictedToBoundsField As Boolean
                    Private isOnField As Boolean
                    Private useRotationBoundsField As Boolean
                    Private lastPoint As Point

                    Public Event PropertyChanged As PropertyChangedEventHandler

                    Public Property DragAllowedArea As Rect
                    Public Property IsRestrictedToBounds As Boolean
                        Get
                            Return isRestrictedToBoundsField
                        End Get
                        Set(value As Boolean)
                            If isRestrictedToBoundsField <> value Then
                                isRestrictedToBoundsField = value
                                OnPropertyChanged("IsRestrictedToBounds")
                            End If
                        End Set
                    End Property
                    Public Property UseRotationBounds As Boolean
                        Get
                            Return useRotationBoundsField
                        End Get
                        Set(value As Boolean)
                            If useRotationBoundsField <> value Then
                                useRotationBoundsField = value
                                OnPropertyChanged("UseRotationBounds")
                            End If
                        End Set
                    End Property
                    Public Property IsOn As Boolean
                        Get
                            Return isOnField
                        End Get
                        Set(value As Boolean)
                            If isOnField <> value Then
                                isOnField = value
                                OnPropertyChanged("IsOn")
                            End If
                        End Set
                    End Property

                    Public ReadOnly Property UseRotaitonBounds As Boolean

                    Private Sub OnPropertyChanged(name As String)
                        RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
                    End Sub
                    Public Sub New(graph As IGraphInternal)
                        MyBase.New(graph)
                    End Sub
                    ' >> raddiagram-howto-customize-dragging-block_7-vb
                    Public Overrides Sub Drag(newPoint As Point)
                        Dim dragPoint = newPoint
                        If IsRestrictedToBounds Then
                            'get the bounds of the selected RadDiagramItems
                            Dim selectionBounds = GetSelectionBounds()
                            'find the drag offset by comparing the coordinates of the last and the new drag position 
                            Dim offset = New Vector(newPoint.X - lastPoint.X, newPoint.Y - lastPoint.Y)
                            'calculate the new bounds of the dragged selected items
                            Dim newBounds = New Rect(selectionBounds.X + offset.X, selectionBounds.Y + offset.Y, selectionBounds.Width, selectionBounds.Height)

                            'if there is no predefined draggable area or 
                            'if the bounds of the dragged selected items are within the predefined draggable area
                            'invoke the default implementation of the DraggingService Drag() method
                            If DragAllowedArea = Rect.Empty OrElse DragAllowedArea.Contains(newBounds) Then
                                MyBase.Drag(newPoint)
                                lastPoint = dragPoint
                                Return
                            End If

                            'if the bounds of the selected items is outside the bounds of the draggable area, 
                            'recalculate the coordinates of the drag point to make sure the bounds of the selected items is inside the draggable area 
                            If DragAllowedArea.Left > newBounds.Left Then
                                dragPoint = New Point(dragPoint.X - (newBounds.Left - DragAllowedArea.Left), dragPoint.Y)
                            ElseIf DragAllowedArea.Right < newBounds.Right Then
                                dragPoint = New Point(dragPoint.X - (newBounds.Right - DragAllowedArea.Right), dragPoint.Y)
                            End If

                            If DragAllowedArea.Top > newBounds.Top Then
                                dragPoint = New Point(dragPoint.X, dragPoint.Y - (newBounds.Top - DragAllowedArea.Top))
                            ElseIf DragAllowedArea.Bottom < newBounds.Bottom Then
                                dragPoint = New Point(dragPoint.X, dragPoint.Y - (newBounds.Bottom - DragAllowedArea.Bottom))
                            End If
                        End If
                    End Sub
                    ' << raddiagram-howto-customize-dragging-block_7-vb

                    Private Function GetSelectionBounds() As MyLocation
                        Throw New NotImplementedException()
                    End Function
                    Friend Class MyLocation
                        Private _Height As Double, _Width As Double, _X As Double, _Y As Double

                        Public Property Height As Double
                            Get
                                Return _Height
                            End Get
                            Friend Set(value As Double)
                                _Height = value
                            End Set
                        End Property

                        Public Property Width As Double
                            Get
                                Return _Width
                            End Get
                            Friend Set(value As Double)
                                _Width = value
                            End Set
                        End Property

                        Public Property X As Double
                            Get
                                Return _X
                            End Get
                            Friend Set(value As Double)
                                _X = value
                            End Set
                        End Property

                        Public Property Y As Double
                            Get
                                Return _Y
                            End Get
                            Friend Set(value As Double)
                                _Y = value
                            End Set
                        End Property
                    End Class
                End Class
            End Class
        End Class


        Friend Class MyDraggingService
            Inherits DraggingService
            Private isRestrictedToBoundsField As Boolean
            Private isOnField As Boolean
            Private useRotationBoundsField As Boolean
            Private lastPoint As Point

            Public Event PropertyChanged As PropertyChangedEventHandler
            Private Function GetSelectionBounds() As MyLocation
                Throw New NotImplementedException()
            End Function
            Friend Class MyLocation
                Private _Height As Double, _Width As Double, _X As Double, _Y As Double

                Public Property Height As Double
                    Get
                        Return _Height
                    End Get
                    Friend Set(value As Double)
                        _Height = value
                    End Set
                End Property

                Public Property Width As Double
                    Get
                        Return _Width
                    End Get
                    Friend Set(value As Double)
                        _Width = value
                    End Set
                End Property

                Public Property X As Double
                    Get
                        Return _X
                    End Get
                    Friend Set(value As Double)
                        _X = value
                    End Set
                End Property

                Public Property Y As Double
                    Get
                        Return _Y
                    End Get
                    Friend Set(value As Double)
                        _Y = value
                    End Set
                End Property
            End Class
            Public Property DragAllowedArea As Rect
            Public Property IsRestrictedToBounds As Boolean
                Get
                    Return isRestrictedToBoundsField
                End Get
                Set(value As Boolean)
                    If isRestrictedToBoundsField <> value Then
                        isRestrictedToBoundsField = value
                        OnPropertyChanged("IsRestrictedToBounds")
                    End If
                End Set
            End Property
            Public Property UseRotationBounds As Boolean
                Get
                    Return useRotationBoundsField
                End Get
                Set(value As Boolean)
                    If useRotationBoundsField <> value Then
                        useRotationBoundsField = value
                        OnPropertyChanged("UseRotationBounds")
                    End If
                End Set
            End Property
            Public Property IsOn As Boolean
                Get
                    Return isOnField
                End Get
                Set(value As Boolean)
                    If isOnField <> value Then
                        isOnField = value
                        OnPropertyChanged("IsOn")
                    End If
                End Set
            End Property

            Public ReadOnly Property UseRotaitonBounds As Boolean

            Private Sub OnPropertyChanged(name As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
            End Sub

            Public Sub New(graph As IGraphInternal)
                MyBase.New(graph)
            End Sub

            ' >> raddiagram-howto-customize-dragging-block_8-vb
            Public Overrides Sub Drag(newPoint As Point)
                Dim dragPoint = newPoint

                If IsOn Then
                    'if the actual bounds of the shape should be within the DragAllowedArea
                    If IsRestrictedToBounds Then
                        'get the bounds of the selected RadDiagramItems
                        Dim selectionBounds = GetSelectionBounds()
                        'find the drag offset by comparing the coordinates of the last and the new drag position 
                        Dim offset = New Vector(newPoint.X - lastPoint.X, newPoint.Y - lastPoint.Y)
                        'calculate the new bounds of the dragged selected items
                        Dim newBounds = New Rect(selectionBounds.X + offset.X, selectionBounds.Y + offset.Y, selectionBounds.Width, selectionBounds.Height)

                        'if there is no predefined draggable area or 
                        'if the bounds of the dragged selected items are within the predefined draggable area
                        'invoke the default implementation of the DraggingService Drag() method
                        If DragAllowedArea = Rect.Empty OrElse DragAllowedArea.Contains(newBounds) Then
                            MyBase.Drag(newPoint)
                            lastPoint = dragPoint
                            Return
                        End If

                        'if the bounds of the selected items is outside the bounds of the draggable area, 
                        'recalculate the coordinates of the drag point to make sure the bounds of the selected items is inside the draggable area 
                        If DragAllowedArea.Left > newBounds.Left Then
                            dragPoint = New Point(dragPoint.X - (newBounds.Left - DragAllowedArea.Left), dragPoint.Y)
                        ElseIf DragAllowedArea.Right < newBounds.Right Then
                            dragPoint = New Point(dragPoint.X - (newBounds.Right - DragAllowedArea.Right), dragPoint.Y)
                        End If

                        If DragAllowedArea.Top > newBounds.Top Then
                            dragPoint = New Point(dragPoint.X, dragPoint.Y - (newBounds.Top - DragAllowedArea.Top))
                        ElseIf DragAllowedArea.Bottom < newBounds.Bottom Then
                            dragPoint = New Point(dragPoint.X, dragPoint.Y - (newBounds.Bottom - DragAllowedArea.Bottom))
                        End If
                    Else
                        'if the mouse position during a drag operation should be restricted within the DragAllowedArea
                        If DragAllowedArea <> Rect.Empty AndAlso Not DragAllowedArea.Contains(newPoint) Then
                            'calculate the proper position of the dragPoint
                            Dim X = dragPoint.X
                            Dim Y = dragPoint.Y
                            If X > DragAllowedArea.Right Then
                                X = DragAllowedArea.Right
                            ElseIf X < DragAllowedArea.Left Then
                                X = DragAllowedArea.Left
                            End If

                            If Y > DragAllowedArea.Bottom Then
                                Y = DragAllowedArea.Bottom
                            ElseIf Y < DragAllowedArea.Top Then
                                Y = DragAllowedArea.Top
                            End If

                            dragPoint = New Point(X, Y)
                        End If
                    End If
                End If
                'invoke the base implementation of the DraggingService Drag() method with the calculated proper coordinates of the dragPoint  
                MyBase.Drag(dragPoint)
                'update the lastPosition property to always keep track of the last drag position
                lastPoint = dragPoint
            End Sub
            ' << raddiagram-howto-customize-dragging-block_8-vb

            ' >> raddiagram-howto-customize-dragging-block_9-vb
            'override this method to get the coordinates of the point where the drag started
            Public Overrides Sub InitializeDrag(point As Point)
                lastPoint = point
                MyBase.InitializeDrag(point)
            End Sub
            ' << raddiagram-howto-customize-dragging-block_9-vb


        End Class
        ' >> raddiagram-howto-customize-dragging-block_10-vb
        Private newDraggingService As MyDragging

        Public Sub Example()
            InitializeNewServices()
        End Sub

        Private Sub InitializeNewServices()
            'initialize MyDragging 
            newDraggingService = New MyDragging(diagram)
            'create a binding with Path=IsOn
            Dim binding As Binding = New Binding("IsOn")
            'use the newDraggingService as a source of the binding
            binding.Source = newDraggingService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the toggleDrag RadToggleButton
            Me.toggleDrag.SetBinding(Controls.Primitives.ToggleButton.IsCheckedProperty, binding)

            'create a binding with Path=IsRestrictedToBounds
            binding = New Binding("IsRestrictedToBounds")
            'use the newDraggingService as a source of the binding
            binding.Source = newDraggingService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the IsRestrictedToBounds RadToggleButton
            Me.IsRestrictedToBounds.SetBinding(Controls.Primitives.ToggleButton.IsCheckedProperty, binding)

            'create a binding with Path=UseRotaitonBounds
            binding = New Binding("UseRotaitonBounds")
            'use the newDraggingService as a source of the binding
            binding.Source = newDraggingService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the useRotaitonBounds RadToggleButton
            Me.useRotaitonBounds.SetBinding(Controls.Primitives.ToggleButton.IsCheckedProperty, binding)
        End Sub
        ' << raddiagram-howto-customize-dragging-block_10-vb
        Private diagram As RadDiagram

        ' >> raddiagram-howto-customize-dragging-block_11-vb
        Public Sub RegisterService()
            Me.InitializeComponent()
            InitializeNewServices()
            diagram.ServiceLocator.Register(Of IDraggingService)(newDraggingService)
        End Sub
        ' << raddiagram-howto-customize-dragging-block_11-vb

        ' >> raddiagram-howto-customize-dragging-block_13-vb
        Private Sub SetRestrictRect(rect As Rect)
            If newDraggingService IsNot Nothing Then newDraggingService.DragAllowedArea = rect.InflateRect(-rect.Width / 4, -rect.Height / 4)
        End Sub

        Private Sub OnDiagramViewportChanged(sender As Object, e As PropertyEventArgs(Of Rect))
            SetRestrictRect(e.NewValue)
            Me.border.Width = e.NewValue.Width / 2 * diagram.Zoom
            Me.border.Height = e.NewValue.Height / 2 * diagram.Zoom
        End Sub
        ' << raddiagram-howto-customize-dragging-block_13-vb
    End Class
End Namespace
