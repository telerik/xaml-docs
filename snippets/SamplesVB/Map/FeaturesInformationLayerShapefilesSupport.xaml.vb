Imports System
Imports System.Windows
Imports System.Windows.Resources
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerShapefilesSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-information-layer-shapefiles-support-block_2-vb
            Me.informationLayer.Reader = New MapShapeReader()
            TryCast(Me.informationLayer.Reader, MapShapeReader).Source = New Uri("/Silverlight.Help.RadMapSamples;component/Data/world.shp", UriKind.RelativeOrAbsolute)
            TryCast(Me.informationLayer.Reader, MapShapeReader).DataSource = New Uri("/Silverlight.Help.RadMapSamples;component/Data/world.dbf", UriKind.RelativeOrAbsolute)
            ' << radmap-features-information-layer-shapefiles-support-block_2-vb


            ' >> radmap-features-information-layer-shapefiles-support-block_3-vb
            Dim shapeResourceInfo As StreamResourceInfo = Application.GetResourceStream(New Uri("/Silverlight.Help.RadMapSamples;component/Data/world.shp", UriKind.RelativeOrAbsolute))
            Dim dbfResourceInfo As StreamResourceInfo = Application.GetResourceStream(New Uri("/Silverlight.Help.RadMapSamples;component/Data/world.dbf", UriKind.RelativeOrAbsolute))
            Dim shapes = ShapeFileReader.Read(shapeResourceInfo.Stream, dbfResourceInfo.Stream)
            For Each shape In shapes
                Me.informationLayer.Items.Add(shape)
            Next
            ' << radmap-features-information-layer-shapefiles-support-block_3-vb

        End Sub





    End Class
End Namespace
