Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.SyntaxEditor.UI.Layers
Imports Telerik.Windows.SyntaxEditor.Core.Tagging
Imports Telerik.Windows.Controls.SyntaxEditor.UI
Imports System.Windows.Media
Imports System.Windows.Shapes
Imports System.Linq

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class FeaturesLayers
        Inherits Window
        Private syntaxEditor As RadSyntaxEditor
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-features-layers-block_3-vb

            syntaxEditor.UILayersBuilder = New CustomUILayersBuilder()
            ' << radsyntaxeditor-features-layers-block_3-vb
        End Sub

        ' >> radsyntaxeditor-features-layers-block_1-vb

        Public Class HighlightOnMouseOverUILayer
            Inherits LineBasedUILayer(Of ClassificationTag)
            Public Overrides ReadOnly Property Name As String
                Get
                    Return "UnderlineOnMouseOver"
                End Get
            End Property

            Public Sub New()
            End Sub

            Protected Overrides Function GetLinePartUIElement(tag As ClassificationTag, span As Telerik.Windows.SyntaxEditor.Core.Text.Span, updateContext As UIUpdateContext) As FrameworkElement
                If tag.ClassificationType IsNot ClassificationTypes.Keyword Then
                    Return Nothing
                End If

                Dim rect = updateContext.Editor.GetLinePartBoundingRectangle(span)
                Dim rectangle As Rectangle = GetElementFromPool(Of Rectangle)()

                rectangle.Width = rect.Width
                rectangle.Height = rect.Height
                rectangle.Fill = New SolidColorBrush(Colors.Transparent)

                AddHandler rectangle.MouseMove, AddressOf Rectangle_MouseMove
                Return rectangle
            End Function

            Private Sub Rectangle_MouseMove(sender As Object, e As System.Windows.Input.MouseEventArgs)
                Dim rectangle = CType(sender, Rectangle)
                rectangle.Fill = New SolidColorBrush(Color.FromArgb(100, 255, 0, 0))
            End Sub

            Protected Overrides Sub ResetPooledElementProperties(element As Object)
                Dim rectangle = CType(element, Rectangle)
                rectangle.ClearValue(Shape.FillProperty)
                RemoveHandler rectangle.MouseMove, AddressOf Rectangle_MouseMove
            End Sub
        End Class
        ' << radsyntaxeditor-features-layers-block_1-vb

        ' >> radsyntaxeditor-features-layers-block_2-vb

        Public Class CustomUILayersBuilder
            Inherits UILayersBuilder
            Private customLayer As HighlightOnMouseOverUILayer
            Public Overrides Sub BuildUILayers(uiLayers As UILayerStack)
                MyBase.BuildUILayers(uiLayers)

                customLayer = New HighlightOnMouseOverUILayer()
                uiLayers.AddLast(customLayer)
            End Sub

            Public Sub ClearCustomLayer()
                For Each item In customLayer.Container.Children.OfType(Of Rectangle)()
                    item.Fill = Brushes.Transparent
                Next
            End Sub
        End Class
        ' << radsyntaxeditor-features-layers-block_2-vb



    End Class
End Namespace
