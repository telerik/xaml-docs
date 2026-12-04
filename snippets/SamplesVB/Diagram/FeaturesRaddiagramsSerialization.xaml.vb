Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports System.Windows.Input
Imports System
Imports System.Globalization
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRaddiagramsSerialization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-raddiagrams-serialization-registering_the_type_of_custom_raddiagramshape-vb
            DiagramConstants.AllowedSerializationTypes.Add(GetType(MyCustomShape))
            ' << raddiagram-features-raddiagrams-serialization-registering_the_type_of_custom_raddiagramshape-vb

            ' >> raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_without_public_key_token-vb
            DiagramConstants.SafeSerializationAssemblies.Add("CustomDiagramElements", String.Empty)
            ' << raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_without_public_key_token-vb

            ' >> raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_with_public_key_token-vb
            DiagramConstants.SafeSerializationAssemblies.Add("CustomDiagramElements", "customdiagramelements-public-key-token-here")
            ' << raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_with_public_key_token-vb
        End Sub

        ' >> raddiagram-features-raddiagrams-serialization-save_load_logic-vb
        Private diagramXMLString As String

        Public Sub MainWindow()
            StyleManager.ApplicationTheme = New Windows8Theme()
            Me.InitializeComponent()
        End Sub

        Private Sub CommandBinding_Executed_Save(sender As Object, e As ExecutedRoutedEventArgs)
            diagramXMLString = Me.diagram.Save()
        End Sub

        Private Sub CommandBinding_Executed_Open(sender As Object, e As ExecutedRoutedEventArgs)
            If Not Equals(diagramXMLString, Nothing) Then
                Me.diagram.Load(diagramXMLString)
            End If
        End Sub

        Private Sub CommandBinding_CanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = Me.diagram.Items.Count > 0
        End Sub
        ' << raddiagram-features-raddiagrams-serialization-save_load_logic-vb
        Friend Class WrapperClass1213
            Private diagram As RadDiagram
            Private diagramXMLString As String
            ' >> raddiagram-features-raddiagrams-serialization-save_load_diagram_viewport-vb
            Private savedZoomFactor As Double
            Private savedDiagramPosition As Point
            Private Sub CommandBinding_Executed_Save(sender As Object, e As ExecutedRoutedEventArgs)
                savedZoomFactor = diagram.Zoom
                savedDiagramPosition = diagram.Viewport.TopLeft
                diagramXMLString = diagram.Save()
            End Sub

            Private Sub CommandBinding_Executed_Open(sender As Object, e As ExecutedRoutedEventArgs)
                If Not Equals(diagramXMLString, Nothing) Then
                    diagram.Load(diagramXMLString)
                    diagram.BringIntoView(savedDiagramPosition, savedZoomFactor)
                End If
            End Sub
            ' << raddiagram-features-raddiagrams-serialization-save_load_diagram_viewport-vb
        End Class


        ' >> raddiagram-features-raddiagrams-serialization-handling_the_shapeserialized_and_shapedeserialized_events-vb
        Private Sub diagram_ShapeDeserialized(sender As Object, e As ShapeSerializationRoutedEventArgs)
            ' load the saved property
            TryCast(e.Shape, RadDiagramShape).Opacity = Convert.ToDouble(e.SerializationInfo("Opacity"), CultureInfo.InvariantCulture)
        End Sub

        Private Sub diagram_ShapeSerialized(sender As Object, e As ShapeSerializationRoutedEventArgs)
            ' save custom or other property
            e.SerializationInfo("Opacity") = TryCast(e.Shape, RadDiagramShape).Opacity.ToInvariant()
        End Sub
        ' << raddiagram-features-raddiagrams-serialization-handling_the_shapeserialized_and_shapedeserialized_events-vb

        ' >> raddiagram-features-raddiagrams-serialization-handling_the_metadataserialized_event-vb
        Private Sub OnMetadataSerialized(sender As Object, e As DiagramSerializationRoutedEventArgs)
            Dim diagram = CType(sender, RadDiagram)
            e.SerializationInfo("Opacity") = diagram.Opacity.ToInvariant()
        End Sub
        ' << raddiagram-features-raddiagrams-serialization-handling_the_metadataserialized_event-vb

        ' >> raddiagram-features-raddiagrams-serialization-handling_the_metadatadeserialized_event-vb
        Private Sub OnMetadataDeserialized(sender As Object, e As DiagramSerializationRoutedEventArgs)
            Dim diagram = CType(sender, RadDiagram)
            diagram.Opacity = Convert.ToDouble(e.SerializationInfo("Opacity"), CultureInfo.InvariantCulture)
        End Sub
        ' << raddiagram-features-raddiagrams-serialization-handling_the_metadatadeserialized_event-vb

        Friend Class CustomGraphSource
            Public Sub New()
            End Sub

            Overridable Public Sub SerializeNode(node As NodeViewModelBase, info As SerializationInfo)
                ' Custom serialization logic
            End Sub
            Overridable Public Function DeserializeNode(shape As IShape, info As SerializationInfo) As NodeViewModelBase
                ' Custom deserialization logic
                Return Nothing
            End Function
        End Class
        Friend Class MyShape2
            Inherits CustomGraphSource
            ' >> raddiagram-features-raddiagrams-serialization-serializenode_override-vb
            Public Overrides Sub SerializeNode(node As NodeViewModelBase, info As SerializationInfo)
                Dim position = info("Position")
                info("Position") = Nothing
                info("MyPosition") = position
                MyBase.SerializeNode(node, info)
            End Sub
            ' << raddiagram-features-raddiagrams-serialization-serializenode_override-vb

            ' >> raddiagram-features-raddiagrams-serialization-deserializenode_override-vb
            Public Overrides Function DeserializeNode(shape As IShape, info As SerializationInfo) As NodeViewModelBase
                Dim node = MyBase.DeserializeNode(shape, info)
                If info("MyPosition") IsNot Nothing Then
                    Dim position = Utils.ToPoint(info("MyPosition").ToString())
                    node.Position = position.Value
                End If
                Return node
            End Function
            ' << raddiagram-features-raddiagrams-serialization-deserializenode_override-vb
        End Class


        ' >> raddiagram-features-raddiagrams-serialization-extending_the_raddiagram_control_and_overriding_the_deserialize_method-vb
        Public Class CustomDiagram
            Inherits RadDiagram
            Public Overrides Sub Deserialize(info As SerializationInfo)
                info(SerializationConstants.BackgroundGridLineStroke) = Nothing

                MyBase.Deserialize(info)
            End Sub
        End Class
        ' << raddiagram-features-raddiagrams-serialization-extending_the_raddiagram_control_and_overriding_the_deserialize_method-vb

        Friend Class MyCustomShape
            Inherits RadDiagramShape
            Public Property CustomProperty As String
        End Class
    End Class
End Namespace
