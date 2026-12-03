Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls
Imports System.Windows.Controls.Primitives
Imports System.Windows.Input
Imports System.Windows.Media
Imports System.Windows.Shapes
Imports Telerik.Windows.DragDrop

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class HowToHowtoCreateCustomDragArrow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_1_creating_custom_arrow_visual-vb
    Public NotInheritable Class ArrowShape
        Inherits Shape
        Public Property X1 As Double
        Public Property Y1 As Double
        Public Property X2 As Double
        Public Property Y2 As Double
        Public Property HeadWidth As Double
        Public Property HeadHeight As Double

        Private Shared Function GetArrowPoints(startPoint As Point, endPoint As Point, arrowWidth As Double, arrowHeight As Double) As Tuple(Of Point, Point)
            arrowHeight = arrowHeight / 2
            Dim theta = Math.Atan2(startPoint.Y - endPoint.Y, startPoint.X - endPoint.X)
            Dim sint = Math.Round(Math.Sin(theta), 2)
            Dim cost = Math.Round(Math.Cos(theta), 2)
            Dim leftPoint As Point = New Point(endPoint.X + (arrowWidth * cost - arrowHeight * sint), endPoint.Y + (arrowWidth * sint + arrowHeight * cost))
            Dim rightPoint As Point = New Point(endPoint.X + (arrowWidth * cost + arrowHeight * sint), endPoint.Y - (arrowHeight * cost - arrowWidth * sint))
            Return New Tuple(Of Point, Point)(leftPoint, rightPoint)
        End Function

        Public Sub UpdateGeometry()
            InvalidateVisual()
        End Sub

        Protected Overrides ReadOnly Property DefiningGeometry As Geometry
            Get
                Return CreateArrowGeometry()
            End Get
        End Property

        Private Function CreateArrowGeometry() As StreamGeometry
            Dim geometry As StreamGeometry = New StreamGeometry() With {
                .FillRule = FillRule.EvenOdd
            }
            Using context As StreamGeometryContext = geometry.Open()
                Dim startPoint As Point = New Point(X1, Y1)
                Dim endPoint As Point = New Point(X2, Y2)
                Dim arrowPoints = GetArrowPoints(startPoint, endPoint, HeadWidth, HeadHeight)
                Dim leftPoint = arrowPoints.Item1
                Dim rightPoint = arrowPoints.Item2
                context.BeginFigure(startPoint, True, False)
                context.LineTo(endPoint, True, True)
                context.LineTo(leftPoint, True, True)
                context.LineTo(endPoint, True, True)
                context.LineTo(rightPoint, True, True)
            End Using
            geometry.Freeze()
            Return geometry
        End Function
    End Class
    ' << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_1_creating_custom_arrow_visual-vb

    ' >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_2_creating_the_dragdrop_attached_behavior_that_updates_the_arrow_visual-vb
    Public Module DragDropManagerUtilities
        Private Const dragStartThreshold As Double = 5
        Private ReadOnly EndPointOffset As Point = New Point(3, 3)
        Private allowDropCache As Boolean
        Private arrowContainer As Popup
        Private arrowVisual As ArrowShape
        Private rootVisual As FrameworkElement

        Sub New()
            rootVisual = Application.Current.MainWindow

            arrowVisual = New ArrowShape()
            arrowVisual.HeadHeight = 10
            arrowVisual.HeadWidth = 10
            arrowVisual.Stroke = Brushes.RoyalBlue
            arrowVisual.StrokeThickness = 3

            arrowContainer = New Popup()
            arrowContainer.AllowsTransparency = True
            arrowContainer.Placement = Primitives.PlacementMode.Relative
            arrowContainer.PlacementTarget = rootVisual
            arrowContainer.Child = arrowVisual

            Call DragDropManager.AddDragOverHandler(rootVisual, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnWindowDragOver), True)
        End Sub

        Public ReadOnly ShowArrowDragCueProperty As DependencyProperty = DependencyProperty.RegisterAttached("ShowArrowDragCue", GetType(Boolean), GetType(DragDropManagerUtilities), New PropertyMetadata(False, AddressOf OnShowArrowDragCueChanged))

        Public Function GetShowArrowDragCue(obj As DependencyObject) As Boolean
            Return obj.GetValue(ShowArrowDragCueProperty)
        End Function

        Public Sub SetShowArrowDragCue(obj As DependencyObject, value As Boolean)
            obj.SetValue(ShowArrowDragCueProperty, value)
        End Sub

        Private Sub OnShowArrowDragCueChanged(target As DependencyObject, args As DependencyPropertyChangedEventArgs)
            Dim element = CType(target, FrameworkElement)
            If args.NewValue Then
                Call DragDropManager.AddDragInitializeHandler(element, New DragInitializeEventHandler(AddressOf OnElementDragInitialize), True)
                Call DragDropManager.AddDragDropCompletedHandler(element, New DragDropCompletedEventHandler(AddressOf OnElementDragDropCompleted), True)
                AddHandler element.Unloaded, AddressOf OnElementUnloaded
            Else
                UnsubscribeFromEvents(element)
            End If
        End Sub

        Private Sub OnElementDragInitialize(sender As Object, e As DragInitializeEventArgs)
            arrowContainer.Width = rootVisual.ActualWidth
            arrowContainer.Height = rootVisual.ActualHeight
            Dim position = Mouse.GetPosition(rootVisual)
            arrowVisual.X1 = CSharpImpl.__Assign(arrowVisual.X2, position.X)
            arrowVisual.Y1 = CSharpImpl.__Assign(arrowVisual.Y2, position.Y)

            allowDropCache = rootVisual.AllowDrop
            rootVisual.AllowDrop = True
        End Sub

        Private Sub OnElementDragDropCompleted(sender As Object, e As DragDropCompletedEventArgs)
            arrowContainer.IsOpen = False
            rootVisual.AllowDrop = allowDropCache
        End Sub

        Private Sub OnWindowDragOver(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            If e.AllowedEffects <> DragDropEffects.None Then
                Dim position = e.GetPosition(rootVisual) - EndPointOffset
                arrowVisual.X2 = position.X
                arrowVisual.Y2 = position.Y
                Call arrowVisual.UpdateGeometry()

                If Not arrowContainer.IsOpen AndAlso GetDistance(arrowVisual.X1, arrowVisual.Y1, arrowVisual.X2, arrowVisual.Y2) >= dragStartThreshold Then
                    arrowContainer.IsOpen = True
                End If
            End If
        End Sub

        Private Sub UnsubscribeFromEvents(element As FrameworkElement)
            Call DragDropManager.RemoveDragInitializeHandler(element, New DragInitializeEventHandler(AddressOf OnElementDragInitialize))
            Call DragDropManager.RemoveDragDropCompletedHandler(element, New DragDropCompletedEventHandler(AddressOf OnElementDragDropCompleted))
            RemoveHandler element.Unloaded, AddressOf OnElementUnloaded
        End Sub

        Private Sub OnElementUnloaded(sender As Object, e As RoutedEventArgs)
            UnsubscribeFromEvents(CType(sender, FrameworkElement))
        End Sub

        Private Function GetDistance(x1 As Double, y1 As Double, x2 As Double, y2 As Double) As Double
            Return Point.Subtract(New Point(x2, y2), New Point(x1, y1)).Length
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Module
    ' << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_2_creating_the_dragdrop_attached_behavior_that_updates_the_arrow_visual-vb

    Public Partial Class MyUserControl
        Public border1 As Border = New Border()
        Public border2 As Border = New Border()

        Private Sub InitializeComponent()
        End Sub
    End Class

    ' >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_4_implementing_a_basic_drag_drop_logic_between_the_border_elements-vb
    Public Partial Class MyUserControl
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
            Call DragDropManager.AddDragInitializeHandler(border1, New DragInitializeEventHandler(AddressOf OnBorderDragInitialize))
            Call DragDropManager.AddDropHandler(border2, New Telerik.Windows.DragDrop.DragEventHandler(AddressOf OnBorderDrop))
        End Sub

        Private Sub OnBorderDragInitialize(sender As Object, e As DragInitializeEventArgs)
            e.AllowedEffects = DragDropEffects.All
            e.DragVisual = New TextBlock() With {
                .Text = "Dragging.."
            }
        End Sub

        Private Sub OnBorderDrop(sender As Object, e As Telerik.Windows.DragDrop.DragEventArgs)
            MessageBox.Show("Dropped.")
        End Sub
    End Class
    ' << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_4_implementing_a_basic_drag_drop_logic_between_the_border_elements-vb

End Namespace
