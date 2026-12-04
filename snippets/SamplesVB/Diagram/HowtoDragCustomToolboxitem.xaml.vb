Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports System.Globalization
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoDragCustomToolboxitem
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-drag-custom-toolboxitem-block_2-vb
        Public Sub ToolboxDragDropExample()
            Me.InitializeComponent()
            AddHandler SerializationService.Default.ItemSerializing, AddressOf Default_ItemSerializing
        End Sub

        Private Sub Default_ItemSerializing(sender As Object, e As SerializationEventArgs(Of IDiagramItem))
            If TypeOf e.Entity Is RadDiagramShape Then
                e.SerializationInfo("MyGeometry") = TryCast(e.Entity, RadDiagramShape).Geometry.ToString(CultureInfo.InvariantCulture)
            End If
        End Sub
        ' << raddiagram-howto-drag-custom-toolboxitem-block_2-vb
        Friend Class ClassWrapper32323

            ' >> raddiagram-howto-drag-custom-toolboxitem-block_4-vb
            Private Sub RadDiagram_ShapeDeserialized(sender As Object, e As ShapeSerializationRoutedEventArgs)
                If TryCast(e.Shape, RadDiagramShape) IsNot Nothing Then
                    TryCast(e.Shape, RadDiagramShape).Geometry = GeometryParser.GetGeometry(e.SerializationInfo("MyGeometry").ToString())
                End If
            End Sub
            ' << raddiagram-howto-drag-custom-toolboxitem-block_4-vb


        End Class
        Friend Class AnotherClass
            Friend Class MyShape
                Inherits RadDiagramShape
                Public Property Header As String
            End Class
            ' >> raddiagram-howto-drag-custom-toolboxitem-block_5-vb
            Private Sub Default_ItemSerializing(sender As Object, e As SerializationEventArgs(Of IDiagramItem))
                If TypeOf e.Entity Is RadDiagramShape Then
                    e.SerializationInfo("MyGeometry") = TryCast(e.Entity, RadDiagramShape).Geometry.ToString(CultureInfo.InvariantCulture)
                    If TypeOf TryCast(e.Entity, RadDiagramShape).DataContext Is MyShape Then e.SerializationInfo("DataContent") = TryCast(TryCast(e.Entity, RadDiagramShape).DataContext, MyShape).Header
                End If
            End Sub
            Private Sub RadDiagram_ShapeDeserialized(sender As Object, e As ShapeSerializationRoutedEventArgs)
                If TryCast(e.Shape, RadDiagramShape) IsNot Nothing Then
                    TryCast(e.Shape, RadDiagramShape).Geometry = GeometryParser.GetGeometry(e.SerializationInfo("MyGeometry").ToString())
                    TryCast(e.Shape, RadDiagramShape).Content = e.SerializationInfo("DataContent").ToString()
                End If
            End Sub
            ' << raddiagram-howto-drag-custom-toolboxitem-block_5-vb
        End Class

        Private Sub RadDiagram_ShapeDeserialized(sender As Object, e As ShapeSerializationRoutedEventArgs)

        End Sub
    End Class
End Namespace
