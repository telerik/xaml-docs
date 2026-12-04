Imports System.Windows
Imports System
Imports Telerik.Windows.Documents.Fixed.UI.Layers
Imports System.Windows.Controls
Imports Telerik.Windows.Documents.Fixed.UI.Extensibility

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class CustomizationAndExtensibilityCustomUiLayer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_1-vb
        Public Class AddTextUILayer
            Implements IUILayer
            Public ReadOnly Property UIElement As Canvas Implements IUILayer.UIElement
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public ReadOnly Property Name As String Implements Telerik.Windows.Documents.Utils.IStackCollectionElement.Name
                Get
                    Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
                End Get
            End Property

            Public Sub Clear() Implements IUILayer.Clear
                Throw New NotImplementedException()
            End Sub

            Public Sub Initialize(context As UILayerInitializeContext) Implements IUILayer.Initialize
                Throw New NotImplementedException()
            End Sub

            Public Sub Update(context As UILayerUpdateContext) Implements IUILayer.Update
                Throw New NotImplementedException()
            End Sub

            Private Class CSharpImpl
                <Obsolete("Please refactor calling code to use normal throw statements")>
                Shared Function __Throw(Of T)(ByVal e As Exception) As T
                    Throw e
                End Function
            End Class
        End Class
        ' << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_1-vb

        ' >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_2-vb
        Public Class CustomUILayersBuilder
            Inherits UILayersBuilder
            Protected Overrides Sub BuildUILayersOverride(uiLayerContainer As IUILayerContainer)
                MyBase.BuildUILayersOverride(uiLayerContainer)

                uiLayerContainer.UILayers.AddAfter(DefaultUILayers.ContentElementsUILayer, New AddTextUILayer())
            End Sub
        End Class
        ' << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_2-vb

        ' >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_3-vb
        Public Sub RegisterLayer()
            Call ExtensibilityManager.RegisterLayersBuilder(New CustomUILayersBuilder())
        End Sub
        ' << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_3-vb

    End Class
End Namespace
