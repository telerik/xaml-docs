Imports System
Imports System.Windows
Imports System.Windows.Resources
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerKmlDataImport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-information-layer-kml-data-import-block_2-vb
            Me.informationLayer.Reader = New MapShapeReader()
            TryCast(Me.informationLayer.Reader, MapShapeReader).Source = New Uri("/MyApp;component/Data/bulgaria.kml", UriKind.RelativeOrAbsolute)
            ' << radmap-features-information-layer-kml-data-import-block_2-vb
        End Sub



        ' >> radmap-features-information-layer-kml-data-import-block_4-vb
        Private Sub LoadKMLData()
            Dim streamResource As StreamResourceInfo = Application.GetResourceStream(New Uri("/MyApp;component/Data/bulgaria.kml", UriKind.RelativeOrAbsolute))
            Dim elements = KmlReader.Read(streamResource.Stream)
            For Each element In elements
                Me.informationLayer.Items.Add(element)
            Next
        End Sub
        ' << radmap-features-information-layer-kml-data-import-block_4-vb

    End Class
End Namespace
