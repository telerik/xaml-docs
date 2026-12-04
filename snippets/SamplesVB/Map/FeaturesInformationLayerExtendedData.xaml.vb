Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerExtendedData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        Private Sub Test1()
            ' >> radmap-features-information-layer-extended-data-block_2-vb
            ' Create extended property set.
            ' It can be shared between the number
            ' of the map shapes.
            Dim propertySet As Telerik.Windows.Controls.Map.ExtendedPropertySet = New Telerik.Windows.Controls.Map.ExtendedPropertySet()
            propertySet.RegisterProperty("Name", "City Name", GetType(String), String.Empty)
            propertySet.RegisterProperty("Population", "Population", GetType(Integer), 0)
            Dim sofiaEllipse As New MapEllipse() With {
                .ShapeFill = New MapShapeFill() With {
                    .Stroke = New SolidColorBrush(Colors.Red),
                    .StrokeThickness = 2,
                    .Fill = New SolidColorBrush(Colors.Transparent)
                },
                .Width = 20,
                .Height = 20,
                .Location = New Location(42.6957539183824, 23.3327663758679)
            }
            ' Create extended data for the ellipse
            ' using existing property set.
            Dim sofiaData As Telerik.Windows.Controls.Map.ExtendedData = New Telerik.Windows.Controls.Map.ExtendedData(propertySet)
            ' Set the extended properties.
            sofiaData.SetValue("Name", "Sofia")
            sofiaData.SetValue("Population", 1300000)

            ' Assign extended data to the map shape.
            sofiaEllipse.ExtendedData = sofiaData
            Me.informationLayer.Items.Add(sofiaEllipse)
            ' << radmap-features-information-layer-extended-data-block_2-vb
        End Sub

        Private Sub Test2()

            ' >> radmap-features-information-layer-extended-data-block_4-vb
            Dim propertySet As Telerik.Windows.Controls.Map.ExtendedPropertySet = New Telerik.Windows.Controls.Map.ExtendedPropertySet()
            propertySet.RegisterProperty("Name", "City Name", GetType(String), String.Empty)
            propertySet.RegisterProperty("Population", "Population", GetType(Integer), 0)
            Dim sofiaEllipse As New MapEllipse() With {
                .ShapeFill = New MapShapeFill() With {
                    .Stroke = New SolidColorBrush(Colors.Red),
                    .StrokeThickness = 2,
                    .Fill = New SolidColorBrush(Colors.Transparent)
                },
                .Width = 20,
                .Height = 20,
                .Location = New Location(42.6957539183824, 23.3327663758679)
            }
            Dim sofiaData As Telerik.Windows.Controls.Map.ExtendedData = New Telerik.Windows.Controls.Map.ExtendedData(propertySet)
            sofiaData.SetValue("Name", "Sofia")
            sofiaData.SetValue("Population", 1300000)
            sofiaEllipse.ExtendedData = sofiaData
            ' Assign tooltip which uses the extended properties.
            Dim tooltip As New ToolTip()
            Dim tooltipBinding As New Binding() With {
                .Converter = New ExtendedDataConverter(),
                .ConverterParameter = "{Name}: {Population} people",
                .Source = sofiaEllipse.ExtendedData
            }
            tooltip.SetBinding(ContentControl.ContentProperty, tooltipBinding)
            ToolTipService.SetToolTip(sofiaEllipse, tooltip)
            Me.informationLayer.Items.Add(sofiaEllipse)
            ' << radmap-features-information-layer-extended-data-block_4-vb
        End Sub
    End Class
End Namespace
