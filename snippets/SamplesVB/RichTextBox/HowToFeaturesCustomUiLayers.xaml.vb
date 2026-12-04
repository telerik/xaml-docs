Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.UI
Imports Telerik.Windows.Documents.UI.Layers

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class HowToFeaturesCustomUiLayers
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private editor As RadRichTextBox = New RadRichTextBox()

        Public Class MyCustomLayer
            Inherits DecorationUILayerBase
            Private ReadOnly customLayerName As String = "CustomLayer"

            ' >> radrichtextbox-how-to-features-custom-ui-layers-block_1-vb
            ' << radrichtextbox-how-to-features-custom-ui-layers-block_1-vb
            Public Overrides Sub UpdateUIViewPortOverride(context As UILayerUpdateContext)
                Throw New NotImplementedException()
            End Sub

            ' >> radrichtextbox-how-to-features-custom-ui-layers-block_2-vb
            Public Overrides ReadOnly Property Name As String
                Get
                    Return customLayerName
                End Get
            End Property
            ' << radrichtextbox-how-to-features-custom-ui-layers-block_2-vb
        End Class

        ' >> radrichtextbox-how-to-features-custom-ui-layers-block_3-vb
        <CustomUILayersBuilder>
        ' << radrichtextbox-how-to-features-custom-ui-layers-block_3-vb
        Public Class CustomLayersBuilder
            Inherits UILayersBuilder

            ' >> radrichtextbox-how-to-features-custom-ui-layers-block_5-vb
            Protected Overrides Sub BuildUILayersOverride(uiLayerContainer As IUILayerContainer)
                uiLayerContainer.UILayers.AddAfter(DefaultUILayers.HighlightDecoration, New MyCustomLayer())
            End Sub
            ' << radrichtextbox-how-to-features-custom-ui-layers-block_5-vb
        End Class

        Private Sub SetCustomLayersBuilder()
            ' >> radrichtextbox-how-to-features-custom-ui-layers-block_4-vb
            editor.UILayersBuilder = New CustomLayersBuilder()
            ' << radrichtextbox-how-to-features-custom-ui-layers-block_4-vb
        End Sub

    End Class
End Namespace
