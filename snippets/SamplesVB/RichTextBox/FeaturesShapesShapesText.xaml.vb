Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesShapesShapesText
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub FormatShapeText()
            ' >> radrichtextbox-features-shapes-shapes-text-block_1-vb

            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertShape(ShapeType.Cube, New Size(100, 100))

            Dim shape As ShapeInline = radRichTextBox.Document.EnumerateChildrenOfType(Of ShapeInline)().First()
            editor.AddShapeTextBox(shape)
            editor.ChangeShapeTextOutlineDash(shape, LineDashType.DashDot)
            editor.ChangeShapeTextOutlineFill(shape, New ShapeSolidFill(Colors.Chocolate))
            editor.ChangeShapeTextOutlineWidth(shape, 3)
            editor.ChangeShapeTextRotation(shape, Telerik.Windows.Documents.DrawingML.Model.TextRotation.Degrees90)

            ' << radrichtextbox-features-shapes-shapes-text-block_1-vb
        End Sub

    End Class
End Namespace
