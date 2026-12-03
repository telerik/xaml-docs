Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerShapeReder
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-information-layer-shape-reder-block_2-vb
            Me.informationLayer.Reader = New MapShapeReader()
            ' << radmap-features-information-layer-shape-reder-block_2-vb

            ' >> radmap-features-information-layer-shape-reder-block_4-vb
            Me.informationLayer.Reader.ToolTipFormat = "CNTRY_NAME"
            ' << radmap-features-information-layer-shape-reder-block_4-vb

            ' >> radmap-features-information-layer-shape-reder-block_6-vb
            Me.informationLayer.Reader.ToolTipFormat = "{SQKM|F2} sq.km."
            ' << radmap-features-information-layer-shape-reder-block_6-vb

            ' >> radmap-features-information-layer-shape-reder-block_8-vb
            Me.informationLayer.Reader.ToolTipFormat = "{CNTRY_NAME} - {SQKM|F2} sq.km."
            ' << radmap-features-information-layer-shape-reder-block_8-vb
        End Sub



    End Class
End Namespace
