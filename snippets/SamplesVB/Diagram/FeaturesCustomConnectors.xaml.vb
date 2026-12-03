Imports System.Linq
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesCustomConnectors
        Inherits Window
        Private diagram As RadDiagram
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-custom-connectors-example_1_adding_a_custom_connector-vb
            Dim shape = New RadDiagramShape()
            Dim connector = New RadDiagramConnector() With {
                .Offset = New Point(1, 0.67),
                .Name = "CustomConnector1"
            }
            shape.Connectors.Add(connector)
            ' << raddiagram-features-custom-connectors-example_1_adding_a_custom_connector-vb


            ' >> raddiagram-features-custom-connectors-example_3_creating_custom_connectors-vb
            Enumerable.ToList(diagram.Shapes).ForEach(Sub(x)
                                                          Dim connectorUpRight = New RadDiagramConnector() With {
                                                                                                                                                                .Offset = New Point(1, 0.25),
                                                                                                                                                                .Name = x.Name & "Connector1"
                                                                                                                                                            }
                                                          Dim connectorDownRight = New RadDiagramConnector() With {
                                                                                                                                                                .Offset = New Point(1, 0.75),
                                                                                                                                                                .Name = x.Name & "Connector2"
                                                                                                                                                            }
                                                          Dim connectorLeftUp = New RadDiagramConnector() With {
                                                                                                                                                                .Offset = New Point(0, 0.25),
                                                                                                                                                                .Name = x.Name & "Connector3"
                                                                                                                                                            }
                                                          Dim connectorLeftDown = New RadDiagramConnector() With {
                                                                                                                                                                .Offset = New Point(0, 0.75),
                                                                                                                                                                .Name = x.Name & "Connector4"
                                                                                                                                                            }

                                                          x.Connectors.Add(connectorUpRight)
                                                          x.Connectors.Add(connectorDownRight)
                                                          x.Connectors.Add(connectorLeftUp)
                                                          x.Connectors.Add(connectorLeftDown)
                                                      End Sub)
            ' << raddiagram-features-custom-connectors-example_3_creating_custom_connectors-vb

            ' >> raddiagram-features-custom-connectors-example_4_attaching_connections-vb
            Dim connection = diagram.AddConnection(diagram.Shapes(0), diagram.Shapes(1), "match1shapeConnector1", "match2shapeConnector3")
            TryCast(connection, RadDiagramConnection).Stroke = New SolidColorBrush() With {
                .Color = Color.FromArgb(255, 255, 116, 2)
            }

            Dim connection2 = diagram.AddConnection(diagram.Shapes(1), diagram.Shapes(2), "match2shapeConnector1", "match3shapeConnector4")
            TryCast(connection2, RadDiagramConnection).Stroke = New SolidColorBrush() With {
                .Color = Color.FromArgb(255, 255, 116, 2)
            }


            Dim connection3 = diagram.AddConnection(diagram.Shapes(0), diagram.Shapes(4), "match1shapeConnector2", "match5shapeConnector3")
            TryCast(connection3, RadDiagramConnection).Stroke = New SolidColorBrush() With {
                .Color = Color.FromArgb(255, 242, 8, 8)
            }

            Dim connection4 = diagram.AddConnection(diagram.Shapes(4), diagram.Shapes(5), "match5shapeConnector1", "match6shapeConnector3")
            TryCast(connection4, RadDiagramConnection).Stroke = New SolidColorBrush() With {
                .Color = Color.FromArgb(255, 242, 8, 8)
            }

            Dim connection5 = New RadDiagramConnection() With {
                .Stroke = New SolidColorBrush() With {
                    .Color = Color.FromArgb(255, 30, 30, 27)
                }
            }
            connection5.Attach(diagram.Shapes(3).Connectors(5), diagram.Shapes(1).Connectors(8))
            diagram.Items.Add(connection5)

            Dim connection6 = New RadDiagramConnection() With {
                .Stroke = New SolidColorBrush() With {
                    .Color = Color.FromArgb(255, 30, 30, 27)
                }
            }
            connection6.Attach(diagram.Shapes(1).Connectors(6), diagram.Shapes(5).Connectors(8))
            diagram.Items.Add(connection6)

            Dim connection7 = New RadDiagramConnection() With {
                .Stroke = New SolidColorBrush() With {
                    .Color = Color.FromArgb(255, 23, 156, 72)
                }
            }
            connection7.Attach(diagram.Shapes(3).Connectors(6), diagram.Shapes(4).Connectors(8))
            diagram.Items.Add(connection7)

            Dim connection8 = New RadDiagramConnection() With {
                .Stroke = New SolidColorBrush() With {
                    .Color = Color.FromArgb(255, 23, 156, 72)
                }
            }
            connection8.Attach(diagram.Shapes(4).Connectors(6), diagram.Shapes(2).Connectors(7))
            diagram.Items.Add(connection8)
            ' << raddiagram-features-custom-connectors-example_4_attaching_connections-vb
        End Sub






        ' >> raddiagram-features-custom-connectors-example_5_making_a_custom_shape_s_connectors_always_visible-vb
        Public Class CustomShape
            Inherits RadDiagramShape
            Shared Sub New()
                Call DefaultStyleKeyProperty.OverrideMetadata(GetType(CustomShape), New FrameworkPropertyMetadata(GetType(CustomShape)))
            End Sub

            Protected Overrides Sub UpdateVisualStates()
                MyBase.UpdateVisualStates()
                VisualStateManager.GoToState(Me, "ConnectorsAdornerVisible", False)
            End Sub
        End Class
        ' << raddiagram-features-custom-connectors-example_5_making_a_custom_shape_s_connectors_always_visible-vb
    End Class
End Namespace
