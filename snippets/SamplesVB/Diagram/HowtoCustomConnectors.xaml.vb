Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCustomConnectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddiagram-howto-custom-connectors-example_1_creating_collection_with_custom_connectors-vb
    Public Class ConnectorProxy
        Public Property Name As String
        Public Property Position As Point
    End Class
    Public Class Node
        Inherits NodeViewModelBase
        Private myConnectorsField As ObservableCollection(Of ConnectorProxy) = New ObservableCollection(Of ConnectorProxy)()

        Public Sub New()
            'Add connectors.
            MyConnectors.Add(New ConnectorProxy() With {
                .Name = "FirstConnector",
                .Position = New Point(0, 0.3)
            })
            MyConnectors.Add(New ConnectorProxy() With {
                .Name = "SecondConnector",
                .Position = New Point(1, 0.3)
            })
            MyConnectors.Add(New ConnectorProxy() With {
                .Name = "ThirdConnector",
                .Position = New Point(0.5, 0.8)
            })
        End Sub

        Public ReadOnly Property MyConnectors As ObservableCollection(Of ConnectorProxy)
            Get
                Return myConnectorsField
            End Get
        End Property
    End Class
    Public Class LinkNode
        Inherits LinkViewModelBase(Of NodeViewModelBase)
    End Class
    Public Class MyGraphSource
        Inherits ObservableGraphSourceBase(Of Node, LinkNode)
        Public Sub New()
            Dim shape1 As Node = New Node() With {
                .Content = "Shape1",
                .Position = New Point(80, 120)
            }
            AddNode(shape1)
        End Sub
    End Class
    ' << raddiagram-howto-custom-connectors-example_1_creating_collection_with_custom_connectors-vb

    ' >> raddiagram-howto-custom-connectors-example_2_creating_attached_property-vb
    Public Module AttachedProperties
        Public Function GetConnectors(obj As DependencyObject) As IEnumerable(Of ConnectorProxy)
            Return CType(obj.GetValue(ConnectorsProperty), IEnumerable(Of ConnectorProxy))
        End Function

        Public Sub SetConnectors(obj As DependencyObject, value As IEnumerable(Of ConnectorProxy))
            obj.SetValue(ConnectorsProperty, value)
        End Sub

        Public ReadOnly ConnectorsProperty As DependencyProperty = DependencyProperty.RegisterAttached("Connectors", GetType(IEnumerable(Of ConnectorProxy)), GetType(AttachedProperties), New PropertyMetadata(Nothing, AddressOf OnConnectorsChanged))

        Private Sub OnConnectorsChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim shape = TryCast(d, RadDiagramShape)
            ' You can also check if the collection is INotifyCollectionChanged if you want to change the connectors runtime.
            ' var connectors = e.NewValue as INotifyCollectionChanged
            Dim connectors = TryCast(e.NewValue, ObservableCollection(Of ConnectorProxy))
            If shape IsNot Nothing AndAlso connectors IsNot Nothing Then
                For Each item In connectors
                    'Note: the item.Name should be a valid x:Name
                    shape.Connectors.Add(New RadDiagramConnector() With {
                        .Name = item.Name,
                        .Offset = item.Position
                    })
                Next
            End If
        End Sub
    End Module
    ' << raddiagram-howto-custom-connectors-example_2_creating_attached_property-vb



End Namespace
