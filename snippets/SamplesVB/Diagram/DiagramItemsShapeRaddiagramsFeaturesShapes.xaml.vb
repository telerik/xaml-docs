Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramItemsShapeRaddiagramsFeaturesShapes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_3-vb
            Dim shape As RadDiagramShape = New RadDiagramShape()
            shape.Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.PredefinedShape)
            ' << raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_3-vb
        End Sub



        ' >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_6-vb
        Public Class EmployeeViewModel
            Public Property ImagePath As String
            Public Property JobPosition As String
            Public Property FirstName As String
            Public Property LastName As String
        End Class

        Private Sub SetDataContext()
            DataContext = New EmployeeViewModel() With {
    .ImagePath = "Images/NancyDavolio.jpg",
    .FirstName = "Nancy",
    .LastName = "Davolio",
    .JobPosition = "President Marketing"
}
        End Sub

        ' << raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_6-vb
    End Class
End Namespace
