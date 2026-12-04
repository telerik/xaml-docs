Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.DrawingML

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesShapesShapes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertShape()
            ' >> radrichtextbox-features-shapes-shapes-block_1-vb

            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertShape(ShapeType.Heart, New Size(100, 100))
            ' << radrichtextbox-features-shapes-shapes-block_1-vb
        End Sub

        Private Sub GetShapes()
            ' >> radrichtextbox-features-shapes-shapes-block_2-vb

            Dim shapes As IEnumerable(Of ShapeInline) = radRichTextBox.Document.EnumerateChildrenOfType(Of ShapeInline)()
            ' << radrichtextbox-features-shapes-shapes-block_2-vb
        End Sub

        Private Sub FormatShape()
            ' >> radrichtextbox-features-shapes-shapes-block_3-vb

            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertShape(ShapeType.ArrowPentagon, New Size(100, 100))

            Dim shape As ShapeInline = radRichTextBox.Document.EnumerateChildrenOfType(Of ShapeInline)().First()
            editor.ChangeShapeOutlineDash(shape, LineDashType.DashDot)
            editor.ChangeShapeOutlineFill(shape, New ShapeSolidFill(Colors.Chocolate))
            editor.ChangeShapeOutlineWidth(shape, 3)
            editor.ChangeShapeRotateAngle(shape, 99)
            ' << radrichtextbox-features-shapes-shapes-block_3-vb
        End Sub

        Private Sub CreateShapeFills()
            ' >> radrichtextbox-features-shapes-shapes-block_4-vb

            Dim noFill As ShapeNoFill = New ShapeNoFill()
            Dim solidFill As ShapeSolidFill = New ShapeSolidFill(Colors.Green)
            Dim patternFill As ShapePatternFill = New ShapePatternFill(PatternType.Cross, Colors.White, Colors.Green)
            Dim gradientFill As ShapeGradientFill = New ShapeGradientFill(New RadialGradientBrush(Colors.White, Colors.Green))
            ' << radrichtextbox-features-shapes-shapes-block_4-vb
        End Sub

        Private Sub GetShapeBody()
            ' >> radrichtextbox-features-shapes-shapes-block_5-vb

            Dim shape As ShapeInline = New ShapeInline()
            Dim doc = shape.Body
            ' << radrichtextbox-features-shapes-shapes-block_5-vb
        End Sub

    End Class
End Namespace
