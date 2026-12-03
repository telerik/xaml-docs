Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCreateCustomShape
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Friend Class WrapperClass23232
            ' >> raddiagram-howto-create-custom-shape-block_1-vb
            Public Class CustomShape
                Inherits Control
                Shared Sub New()
                    Call DefaultStyleKeyProperty.OverrideMetadata(GetType(CustomShape), New FrameworkPropertyMetadata(GetType(CustomShape)))
                End Sub
            End Class
            ' << raddiagram-howto-create-custom-shape-block_1-vb
        End Class





        ' >> raddiagram-howto-create-custom-shape-block_6-vb
        Public Class CustomDiagram
            Inherits RadDiagram
            Protected Overrides Function IsItemItsOwnShapeContainerOverride(item As Object) As Boolean
                Return TypeOf item Is CustomShape
            End Function

            Protected Overrides Function GetShapeContainerForItemOverride(item As Object) As Telerik.Windows.Diagrams.Core.IShape
                Return New CustomShape()
            End Function
        End Class
        ' << raddiagram-howto-create-custom-shape-block_6-vb
    End Class
    ' >> raddiagram-howto-create-custom-shape-block_3-vb
    Public Class CustomShape
        Inherits Diagrams.RadDiagramShapeBase

    End Class
    ' << raddiagram-howto-create-custom-shape-block_3-vb
End Namespace
