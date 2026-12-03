Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports System.ComponentModel
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomizeResizing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-customize-resizing-block_3-vb
        Public Class MyResizing_Simple
            Inherits ResizingService
            Public Sub New(owner As RadDiagram)
                MyBase.New(TryCast(owner, IGraphInternal))
            End Sub

            Protected Overrides Function CalculateNewDelta(newPoint As Point) As Point
                Return MyBase.CalculateNewDelta(newPoint)
            End Function
        End Class
        ' << raddiagram-howto-customize-resizing-block_3-vb

        ' >> raddiagram-howto-customize-resizing-block_4-vb
        Public Class MyResizing
            Inherits ResizingService
            Implements INotifyPropertyChanged
            Private canResizeHeightField As Boolean
            Private canResizeWidthField As Boolean

            Public Sub New(owner As RadDiagram)
                MyBase.New(TryCast(owner, IGraphInternal))
                'Initialize the boolean properties that will control the availability of the resizing
                CanResizeWidth = True
                CanResizeHeight = True
            End Sub

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Property CanResizeWidth As Boolean
                Get
                    Return canResizeWidthField
                End Get
                Set(value As Boolean)
                    If canResizeWidthField <> value Then
                        canResizeWidthField = value
                        OnPropertyChaged("CanResizeWidth")
                    End If
                End Set
            End Property
            Public Property CanResizeHeight As Boolean
                Get
                    Return canResizeHeightField
                End Get
                Set(value As Boolean)
                    If canResizeHeightField <> value Then
                        canResizeHeightField = value
                        OnPropertyChaged("CanResizeHeight")
                    End If
                End Set
            End Property

            Protected Overrides Function CalculateNewDelta(newPoint As Point) As Point
                'calculate the size change using the defaul calulation mechanism
                Dim newDelta = MyBase.CalculateNewDelta(newPoint)
                'use the boolean properties to determine whether to apply any changes in the size of the manipulated item
                Return New Point(If(CanResizeWidth, newDelta.X, 0), If(CanResizeHeight, newDelta.Y, 0))
            End Function

            Private Sub OnPropertyChaged(name As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(name))
            End Sub
        End Class
        ' << raddiagram-howto-customize-resizing-block_4-vb

        ' >> raddiagram-howto-customize-resizing-block_5-vb
        Private newResizingService As MyResizing

        Public Sub Example()
            Me.InitializeComponent()

            InitializeNewServices()
        End Sub

        Private Sub InitializeNewServices()
            'initialize the newResizingService
            newResizingService = New MyResizing(Me.diagram)
            'create a binding with Path=CanResizeWidth
            Dim binding As Binding = New Binding("CanResizeWidth")
            'use the newResizingService as a source of the binding
            binding.Source = newResizingService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the resizeWidth RadToggleButton
            Me.resizeWidth.SetBinding(Controls.Primitives.ToggleButton.IsCheckedProperty, binding)

            'create a binding with Path=CanResizeHeight
            binding = New Binding("CanResizeHeight")
            'use the newResizingService as a source of the binding
            binding.Source = newResizingService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the resizeHeight RadToggleButton
            Me.resizeHeight.SetBinding(Controls.Primitives.ToggleButton.IsCheckedProperty, binding)
        End Sub
        ' << raddiagram-howto-customize-resizing-block_5-vb

        ' >> raddiagram-howto-customize-resizing-block_6-vb
        Public Sub Example2()
            Me.InitializeComponent()

            InitializeNewServices()
            Me.diagram.ServiceLocator.Register(Of IResizingService)(newResizingService)
        End Sub
        ' << raddiagram-howto-customize-resizing-block_6-vb
    End Class
End Namespace
