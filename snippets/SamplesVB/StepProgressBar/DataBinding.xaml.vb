Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.StepProgressBar
    Public Partial Class DataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radstepprogressbar-data-binding-block_2-vb
        Public Class StepInfo
            Public Property Text As String
            Public Property AdditionalText As String
        End Class

        Public Class MainViewModel
            Inherits ViewModelBase
            Private selectedStepField As StepInfo
            Private stepShapeGeometryField As Geometry

            Public Property StepShapeGeometry As Geometry
                Get
                    Return stepShapeGeometryField
                End Get
                Set(value As Geometry)
                    stepShapeGeometryField = value
                    MyBase.OnPropertyChanged("StepShapeGeometry")
                End Set
            End Property

            Public Property Steps As ObservableCollection(Of StepInfo)

            Public Property SelectedStep As StepInfo
                Get
                    Return selectedStepField
                End Get
                Set(value As StepInfo)
                    selectedStepField = value
                    MyBase.OnPropertyChanged("SelectedStep")
                End Set
            End Property

            Public Sub New()
                Steps = New ObservableCollection(Of StepInfo)()
                Steps.Add(New StepInfo() With {
                    .Text = "Your Cart",
                    .AdditionalText = "Step 1"
                })
                Steps.Add(New StepInfo() With {
                    .Text = "Cart",
                    .AdditionalText = "Step 2"
                })
                Steps.Add(New StepInfo() With {
                    .Text = "Payment",
                    .AdditionalText = "Step 3"
                })

                Dim geometry = New RectangleGeometry(New Rect(0, 0, 1, 1))
                geometry.Transform = New RotateTransform(45)
                StepShapeGeometry = geometry
            End Sub
        End Class
        ' << radstepprogressbar-data-binding-block_2-vb



    End Class
    Friend Class MainWindow
        Inherits Window
        Public Sub InitializeComponent()

        End Sub
        ' >> radstepprogressbar-data-binding-block_4-vb
        Public Sub New()
            InitializeComponent()
            DataContext = New MainViewModel()
        End Sub
        ' << radstepprogressbar-data-binding-block_4-vb
        Friend Class MainViewModel
        End Class
    End Class
End Namespace
