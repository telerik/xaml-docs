Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.UI
Imports Telerik.Windows.Documents.UI.Layers

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class Performance
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-performance-block_1-vb
        Friend Class MyCustomUILayerBuilder
            Inherits UILayersBuilder
            Protected Overrides Sub BuildUILayersOverride(uiLayerContainer As IUILayerContainer)
                MyBase.BuildUILayersOverride(uiLayerContainer)
                uiLayerContainer.UILayers.Remove(DefaultUILayers.TableCellBordersResizeLayer)
            End Sub
        End Class
        ' << radrichtextbox-performance-block_1-vb

    End Class
End Namespace
