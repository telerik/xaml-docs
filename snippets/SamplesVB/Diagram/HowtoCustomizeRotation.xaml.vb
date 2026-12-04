Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports System.Windows.Data
Imports System.Windows.Controls
Imports System

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomizeRotation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-customize-rotation-block_3-vb
        Public Class MyRotation
            Inherits RotationService
            Private rotationStepField As Integer

            Public Sub New(owner As RadDiagram)
                MyBase.New(TryCast(owner, IGraphInternal))
                'initialize the RotationStep property
                RotationStep = 1
            End Sub

            Public Property RotationStep As Integer
                Get
                    Return rotationStepField
                End Get
                Set(value As Integer)
                    rotationStepField = value
                End Set
            End Property

            Protected Overrides Function CalculateRotationAngle(newPoint As Point) As Double
                'take the angle calculated by the default rotation mechanism
                Dim angle = MyBase.CalculateRotationAngle(newPoint)
                'change that angle based on the user-defined value of the RotationStep property
                Return CSharpImpl.__Assign(angle, Math.Floor(angle / RotationStep) * RotationStep)
            End Function

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
                Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                    target = value
                    Return value
                End Function
            End Class
        End Class
        ' << raddiagram-howto-customize-rotation-block_3-vb

        ' >> raddiagram-howto-customize-rotation-block_4-vb
        Private newRotationService As MyRotation
        Private Sub InitializeNewServices()
            'initialize the newRotationService and define a default RotationStep
            newRotationService = New MyRotation(Me.diagram) With {
                .RotationStep = 45
            }
            'create a binding with Path=RotationStep
            Dim binding As Binding = New Binding("RotationStep")
            'use the newRotationService as a source of the binding
            binding.Source = newRotationService
            binding.Mode = BindingMode.TwoWay
            'apply the binding on the rotationStep TextBox
            Me.rotationStep.SetBinding(TextBox.TextProperty, binding)
        End Sub
        ' << raddiagram-howto-customize-rotation-block_4-vb

        ' >> raddiagram-howto-customize-rotation-block_5-vb
        Public Sub Example()
            Me.InitializeComponent()

            InitializeNewServices()
            Me.diagram.ServiceLocator.Register(Of IRotationService)(newRotationService)
        End Sub
        ' << raddiagram-howto-customize-rotation-block_5-vb
    End Class
End Namespace
