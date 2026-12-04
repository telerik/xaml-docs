Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports Telerik.Windows.Input.Touch
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class GesturesCreatingCustomGesture
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class TwoFingerTapGestureRecognizerStub
            ' >> touchmanager-gestures-creating-custom-gesture-block_2-vb
            Public Class TwoFingerTapGestureRecognizer
                Inherits GestureRecognizerBase
                Public Sub New(element As UIElement)
                    MyBase.New(element)
                End Sub

                Public Overrides Sub OnTouchEnter(args As GestureRecognizerEventArgs)
                End Sub

                Public Overrides Sub OnTouchDown(args As GestureRecognizerEventArgs)
                    ' code here
                End Sub

                Public Overrides Sub OnTouchMove(args As GestureRecognizerEventArgs)
                End Sub

                Public Overrides Sub OnTouchUp(args As GestureRecognizerEventArgs)
                    ' code here
                End Sub

                Public Overrides Sub OnTouchLeave(args As GestureRecognizerEventArgs)
                    ' code here
                End Sub
            End Class
            ' << touchmanager-gestures-creating-custom-gesture-block_2-vb
        End Class

        Public Class TwoFingerTapGestureRecognizer
            Inherits GestureRecognizerBase
            Public Sub New(element As UIElement)
                MyBase.New(element)
            End Sub

            Public Property HasGestureHandlers As Boolean

            Public Overrides Sub OnTouchEnter(args As GestureRecognizerEventArgs)
            End Sub

            Public Overrides Sub OnTouchMove(args As GestureRecognizerEventArgs)
            End Sub

            ' >> touchmanager-gestures-creating-custom-gesture-block_4-vb
            Private Shared ReadOnly AllowedInterval As TimeSpan = TimeSpan.FromMilliseconds(300)
            Private Shared ReadOnly MaxTouchCount As Integer = 2
            Private originTouchTime As Date
            Private isTwoFingerGesture As Boolean
            Private touchIds As List(Of Integer) = New List(Of Integer)()
            Private handlers As List(Of WeakReference) = New List(Of WeakReference)()
            ' << touchmanager-gestures-creating-custom-gesture-block_4-vb

            ' >> touchmanager-gestures-creating-custom-gesture-block_6-vb
            Public Overrides Sub OnTouchDown(args As GestureRecognizerEventArgs)
                touchIds.Add(args.TouchId)
                If touchIds.Count = 1 Then
                    originTouchTime = Date.Now
                End If
                isTwoFingerGesture = touchIds.Count = MaxTouchCount
            End Sub
            ' << touchmanager-gestures-creating-custom-gesture-block_6-vb

            ' >> touchmanager-gestures-creating-custom-gesture-block_8-vb
            Public Overrides Sub OnTouchLeave(args As GestureRecognizerEventArgs)
                touchIds.Remove(args.TouchId)
            End Sub
            ' << touchmanager-gestures-creating-custom-gesture-block_8-vb

            ' >> touchmanager-gestures-creating-custom-gesture-block_10-vb
            Public Overrides Sub OnTouchUp(args As GestureRecognizerEventArgs)
                touchIds.Remove(args.TouchId)
                If touchIds.Count = 0 AndAlso isTwoFingerGesture Then
                    Dim ellapsed = Date.Now - originTouchTime
                    If ellapsed <= AllowedInterval AndAlso GestureManager.CanActivateGesture(Element, "TwoFingerTapGesture") Then
                        Dim token = GestureManager.ActivateGesture(Element, "TwoFingerTapGesture", Nothing)
                        GestureExtensions.RaiseTwoFingerTap(Element)
                        token.DeactivateGesture()
                    End If
                End If
            End Sub
            ' << touchmanager-gestures-creating-custom-gesture-block_10-vb

            ' >> touchmanager-gestures-creating-custom-gesture-block_12-vb
            Public Sub [AddHandler](handler As RoutedEventHandler)
                handlers.Add(New WeakReference(handler))
                HasGestureHandlers = True
            End Sub

            Public Sub [RemoveHandler](handler As RoutedEventHandler)
                For i = handlers.Count - 1 To 0 Step -1
                    Dim target = TryCast(handlers(i).Target, RoutedEventHandler)
                    If handler Is target OrElse target Is Nothing Then
                        handlers.RemoveAt(i)
                    End If
                Next
                HasGestureHandlers = handlers.Count > 0
            End Sub
            ' << touchmanager-gestures-creating-custom-gesture-block_12-vb
        End Class

        ' >> touchmanager-gestures-creating-custom-gesture-block_14-vb
        Public Class TwoFingerTapGestureRecognizerFactory
            Implements IGestureRecognizerFactory
            Public Function CreateGestureRecognizer(element As UIElement) As GestureRecognizerBase Implements IGestureRecognizerFactory.CreateGestureRecognizer
                Return New TwoFingerTapGestureRecognizer(element)
            End Function

            Public ReadOnly Property Priority As Integer Implements IGestureRecognizerFactory.Priority
                Get
                    Return 0
                End Get
            End Property

            Public Sub RegisterGestureTransitions() Implements IGestureRecognizerFactory.RegisterGestureTransitions
            End Sub
        End Class
        ' << touchmanager-gestures-creating-custom-gesture-block_14-vb

        Public Class Block16Container
            Private Shared ReadOnly TwoFingerTapEvent As RoutedEvent = EventManager.RegisterRoutedEvent("TwoFingerTap", RoutingStrategy.Direct, GetType(RoutedEventHandler), GetType(Telerik.Windows.Input.Touch.TouchManager))

            Private uiElement As UIElement
            Private handler As RoutedEventHandler
            Private element As UIElement

            Private Sub Block16Wrapper()
                ' >> touchmanager-gestures-creating-custom-gesture-block_17-vb
                Call GestureManager.RegisterGestureRecognizerFactory(New TwoFingerTapGestureRecognizerFactory())
                '-----------
                Dim recognizer = GestureManager.GetOrCreateGestureRecognizer(Of TwoFingerTapGestureRecognizer)(uiElement)
                recognizer.AddHandler(handler)
                element.AddHandler(TwoFingerTapEvent, handler, False)
                ' << touchmanager-gestures-creating-custom-gesture-block_17-vb
            End Sub
        End Class

        ' >> touchmanager-gestures-creating-custom-gesture-block_19-vb
        Public Class GestureExtensions
            Private Shared ReadOnly TwoFingerTapEvent As RoutedEvent = EventManager.RegisterRoutedEvent("TwoFingerTap", RoutingStrategy.Direct, GetType(RoutedEventHandler), GetType(Telerik.Windows.Input.Touch.TouchManager))

            Public Shared Sub AddTwoFingerTapEventHandler(element As UIElement, handler As RoutedEventHandler)
                Dim recognizer = GestureManager.GetOrCreateGestureRecognizer(Of TwoFingerTapGestureRecognizer)(element)
                recognizer.AddHandler(handler)
                element.AddHandler(TwoFingerTapEvent, handler, False)
            End Sub

            Friend Shared Sub RaiseTwoFingerTap(element As UIElement)
                element.RaiseEvent(New RoutedEventArgs(TwoFingerTapEvent, element))
            End Sub
        End Class
        ' << touchmanager-gestures-creating-custom-gesture-block_19-vb

        Public Partial Class Example
            Inherits UserControl
            Private element As UIElement

            Private Sub InitializeComponent()
            End Sub
        End Class

        ' >> touchmanager-gestures-creating-custom-gesture-block_21-vb
        Public Partial Class Example
            Inherits UserControl
            Shared Sub New()
                Call GestureManager.RegisterGestureRecognizerFactory(New TwoFingerTapGestureRecognizerFactory())
            End Sub

            Public Sub New()
                InitializeComponent()
                Call GestureExtensions.AddTwoFingerTapEventHandler(element, New RoutedEventHandler(AddressOf OnElementTwoFingerTap))
            End Sub

            Private Sub OnElementTwoFingerTap(sender As Object, e As RoutedEventArgs)
                element.Opacity = If(element.Opacity = 1, 0.5, 1)
            End Sub
        End Class
        ' << touchmanager-gestures-creating-custom-gesture-block_21-vb

    End Class
End Namespace
