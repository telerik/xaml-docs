Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Xml
Imports System.Windows.Resources
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerVirtualization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    ' >> radmap-features-visualization-layer-virtualization-block_2-vb
    Public Class MyVirtualizationSource
        Implements IMapItemsVirtualizationSource
        Private document As XmlDocument

        Public Sub New()
            Dim streamInfo As StreamResourceInfo = Application.GetResourceStream(New Uri("/TestMapFeatures;component/Resources/GeoData/StoresLocation.xml", UriKind.Relative))

            document = New XmlDocument()
            document.Load(streamInfo.Stream)
        End Sub

        Public Sub MapItemsRequest(sender As Object, eventArgs As MapItemsRequestEventArgs) Implements IMapItemsVirtualizationSource.MapItemsRequest
            Dim minZoom = eventArgs.MinZoom
            Dim upperLeft = eventArgs.UpperLeft
            Dim lowerRight = eventArgs.LowerRight

            If document Is Nothing Then Return

            If minZoom = 3 Then
                ' request areas
                Dim list = GetStores(upperLeft.Latitude, upperLeft.Longitude, lowerRight.Latitude, lowerRight.Longitude, StoreType.Area)

                eventArgs.CompleteItemsRequest(list)
            End If

            If minZoom = 9 Then
                ' request areas
                Dim list = GetStores(upperLeft.Latitude, upperLeft.Longitude, lowerRight.Latitude, lowerRight.Longitude, StoreType.Store)

                eventArgs.CompleteItemsRequest(list)
            End If
        End Sub

        Friend Function GetStores(upperLeftLat As Double, upperLeftLong As Double, lowerRightLat As Double, lowerRightLong As Double, storeType As StoreType) As List(Of StoreLocation)
            Dim locations As List(Of StoreLocation) = New List(Of StoreLocation)()

            Dim latLonCondition = "[number(@Latitude) < " & upperLeftLat.ToString(CultureInfo.InvariantCulture) & " and number(@Latitude) > " & lowerRightLat.ToString(CultureInfo.InvariantCulture) & " and number(@Longitude) > " & upperLeftLong.ToString(CultureInfo.InvariantCulture) & " and number(@Longitude) < " & lowerRightLong.ToString(CultureInfo.InvariantCulture) & "]"

            Select Case storeType
                Case StoreType.Area
                    Dim nodeList = document.SelectNodes("/StoresLocation/Area" & latLonCondition)
                    For Each node As XmlNode In nodeList
                        Dim element = CType(node, XmlElement)

                        locations.Add(New StoreLocation(Convert.ToDouble(element.GetAttribute("Latitude"), CultureInfo.InvariantCulture), Convert.ToDouble(element.GetAttribute("Longitude"), CultureInfo.InvariantCulture), element.GetAttribute("Name"), StoreType.Area))
                    Next

                Case StoreType.Store
                    Dim nodeList = document.SelectNodes("/StoresLocation/Area/*" & latLonCondition)
                    For Each node As XmlNode In nodeList
                        Dim element = CType(node, XmlElement)

                        locations.Add(New StoreLocation(Convert.ToDouble(element.GetAttribute("Latitude"), CultureInfo.InvariantCulture), Convert.ToDouble(element.GetAttribute("Longitude"), CultureInfo.InvariantCulture), element.GetAttribute("Name"), If(Equals(element.LocalName, "Market"), StoreType.Market, StoreType.Store)))
                    Next
            End Select

            Return locations
        End Function


    End Class
    ' << radmap-features-visualization-layer-virtualization-block_2-vb
    Public Enum StoreType
        Area
        Market
        Store
    End Enum

    Public Class StoreLocation
        Private v1 As Double
        Private v2 As Double
        Private v3 As String
        Private value As Object

        Public Sub New(v1 As Double, v2 As Double, v3 As String, value As Object)
            Me.v1 = v1
            Me.v2 = v2
            Me.v3 = v3
            Me.value = value
        End Sub
    End Class
    Friend Class StoreTemplateSelector
        Inherits DataTemplateSelector
        Public Property AreaTemplate As DataTemplate
        Public Property MarketTemplate As DataTemplate
        Public Property StoreTemplate As DataTemplate
    End Class
End Namespace
