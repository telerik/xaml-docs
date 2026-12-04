Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Map
Imports WpfApplication.SamplesCS.Callout.HowToMapIntegration

Namespace WpfApplication.SamplesCS.Callout
    Public Partial Class HowToMapIntegration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcallout-how-to-map-integration-example_1_set_up_our_map_object-vb
        Public Class MapItem
            Inherits ViewModelBase
            Private captionField As String = String.Empty
            Private locationField As Location = Location.Empty

            Public Sub New(caption As String, location As Location)
                Me.Caption = captionField
                Me.Location = locationField
            End Sub

            Public Property Caption As String
                Get
                    Return captionField
                End Get

                Set(value As String)
                    captionField = value
                    OnPropertyChanged("Caption")
                End Set
            End Property

            Public Property Location As Location
                Get
                    Return locationField
                End Get

                Set(value As Location)
                    locationField = value
                    OnPropertyChanged("Location")
                End Set
            End Property
        End Class
        ' << radcallout-how-to-map-integration-example_1_set_up_our_map_object-vb

        ' >> radcallout-how-to-map-integration-example_3_create_map_items-vb
        Public Class ViewModel
            Public Property Data As ObservableCollection(Of MapItem)
            Public Sub New()
                Data = GetMapData()
            End Sub

            Private Function GetMapData() As ObservableCollection(Of MapItem)
                Dim data As ObservableCollection(Of MapItem) = New ObservableCollection(Of MapItem) From {
    New MapItem("Sofia", New Location(42.6957539183824, 23.3327663758679)),
    New MapItem("Plovdiv", New Location(42.1429369264591, 24.7498095849434)),
    New MapItem("Burgas", New Location(42.5131732087098, 27.4611884843576)),
    New MapItem("Varna", New Location(43.2073941930888, 27.9275176988258))
}

                Return data
            End Function
        End Class
        ' << radcallout-how-to-map-integration-example_3_create_map_items-vb
    End Class
    Friend Class ExampleWindow
        Private Sub InitializeComponent()

        End Sub
        Private Property DataContext As Object
        Private visualizationLayer As VisualizationLayer = New VisualizationLayer()

        ' >> radcallout-how-to-map-integration-example_4_set_datacontext_of_the_mainwindow-xaml
        Public Sub New()
            InitializeComponent()
            DataContext = New ViewModel()
        End Sub
        ' << radcallout-how-to-map-integration-example_4_set_datacontext_of_the_mainwindow-xaml


        Public Partial Class MainWindow
            Inherits Window
            Private visualizationLayer As VisualizationLayer
            Private Sub InitializeComponent()

            End Sub

            ' >> radcallout-how-to-map-integration-example_5-xaml
            Public Sub New()
                InitializeComponent()
                DataContext = New ViewModel()
                AddHandler visualizationLayer.SelectionChanged, AddressOf VisualizationLayer_SelectionChanged
            End Sub

            Private Sub VisualizationLayer_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
                Dim layer As VisualizationLayer = TryCast(sender, VisualizationLayer)
                layer.ClearSelection(True)

                If e.AddedItems IsNot Nothing AndAlso e.AddedItems.Count > 0 Then
                    Dim item = CType(e.AddedItems(0), MapItem)
                    Dim container = layer.GetContainerFromItem(item)
                    If container IsNot Nothing Then
                        Dim placementTarget = CType(container, FrameworkElement)
                        ShowCalloutPopup(placementTarget, item)
                    End If
                End If
            End Sub

            Private Sub ShowCalloutPopup(placementTarget As FrameworkElement, item As MapItem)
                Call CalloutPopupService.CloseAll()

                Dim calloutContentTemplate As DataTemplate = TryCast(TryFindResource("CalloutContentTemplate"), DataTemplate)
                If calloutContentTemplate IsNot Nothing Then
                    Dim radCallout = New RadCallout() With {
    .DataContext = item,
    .ContentTemplate = calloutContentTemplate,
    .ArrowAnchorPoint = New Point(0.18, 1.2),
    .ArrowBasePoint1 = New Point(0.15, 0.5),
    .ArrowBasePoint2 = New Point(0.45, 0.5),
    .TextAlignment = TextAlignment.Left,
    .UseLayoutRounding = True,
    .Width = 280
}

                    radCallout.SetBinding(ContentProperty, New Binding())
                    Dim popupSettings As CalloutPopupSettings = New CalloutPopupSettings() With {
                        .AutoClose = False,
                        .HorizontalOffset = radCallout.Width / 3,
                        .VerticalOffset = -2
                    }

                    CalloutPopupService.Show(radCallout, placementTarget, popupSettings)
                End If
            End Sub
            ' << radcallout-how-to-map-integration-example_5-xaml
        End Class

    End Class

End Namespace
