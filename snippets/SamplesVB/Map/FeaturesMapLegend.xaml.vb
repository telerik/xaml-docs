Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesMapLegend
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-map-legend-block_3-vb
            Me.radMap.Provider = New EmptyProvider()
            ' << radmap-features-map-legend-block_3-vb
        End Sub



    End Class
End Namespace
