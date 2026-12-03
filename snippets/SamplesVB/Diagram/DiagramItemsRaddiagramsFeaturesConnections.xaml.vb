Imports System
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramItemsRaddiagramsFeaturesConnections
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_3_add_connectionpoints-vb
            Me.xConnection.ConnectionPoints.Add(New Point(300, 140))
            Me.xConnection.ConnectionPoints.Add(New Point(420, 200))
            Me.xConnection.ConnectionPoints.Add(New Point(440, 300))
            ' << raddiagram-diagram-items-raddiagrams-features-connections-example_3_add_connectionpoints-vb

            ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_6_set_bezier_offset-vb
            DiagramConstants.BezierAutoOffset = 40
            ' << raddiagram-diagram-items-raddiagrams-features-connections-example_6_set_bezier_offset-vb

            ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_7_add_connectionpoints_to_bezier_connection_type-vb
            Me.xDiagram.Connections(0).ConnectionPoints(0) = New Point(100, 100)
            Me.xDiagram.Connections(0).ConnectionPoints(1) = New Point(220, 200)
            Me.xDiagram.Connections(0).IsModified = True
            ' << raddiagram-diagram-items-raddiagrams-features-connections-example_7_add_connectionpoints_to_bezier_connection_type-vb

            ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_8_using_setbezierhandles_method-vb
            TryCast(Me.xDiagram.Connections(0), RadDiagramConnection).SetBezierHandles(New Point(100, 100), New Point(220, 200))
            ' << raddiagram-diagram-items-raddiagrams-features-connections-example_8_using_setbezierhandles_method-vb

            ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_10_add_connectionpoints_to_spline_connection-vb
            Me.xDiagram.Connections(0).ConnectionPoints.Add(New Point(140, 20))
            Me.xDiagram.Connections(0).ConnectionPoints.Add(New Point(250, 150))
            Me.xDiagram.Connections(0).ConnectionPoints.Add(New Point(350, 50))
            ' << raddiagram-diagram-items-raddiagrams-features-connections-example_10_add_connectionpoints_to_spline_connection-vb
        End Sub



        ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_25_create_business_object-vb
        Public Class DataItem
            Inherits ViewModelBase
            Private ipAddressField As String
            Public Property IpAddress As String
                Get
                    Return ipAddressField
                End Get
                Set(value As String)
                    ipAddressField = value
                    OnPropertyChanged("IpAddress")
                End Set
            End Property
        End Class
        Public Sub SetDataContext()
            DataContext = New DataItem() With {
                .IpAddress = "192.168.92.0"
            }
        End Sub
        ' << raddiagram-diagram-items-raddiagrams-features-connections-example_25_create_business_object-vb

        ' >> raddiagram-diagram-items-raddiagrams-features-connections-example_28_create_custom_connection-vb
        Public Class CustomConnection
            Inherits RadDiagramConnection
            Protected Overrides Function CreateGeometry(bridgeType As BridgeType, roundedCorners As Boolean) As Geometry
                Dim newGeometry = New GeometryGroup()

                Dim startX = StartPoint.X
                Dim startY = StartPoint.Y

                Dim boundsLeft = Math.Min(StartPoint.X, EndPoint.X)
                Dim boundsTop = Math.Min(StartPoint.Y, EndPoint.Y)

                Dim offsetX = Math.Abs(EndPoint.X - StartPoint.X)
                Dim offsetY = Math.Abs(EndPoint.Y - StartPoint.Y)
                Dim segmentsCount = CInt(Math.Max(3, Math.Max(offsetX / Math.Pow(offsetX, 0.5) / 3, offsetY / Math.Pow(offsetY, 0.5) / 3)))

                Dim xStep = (EndPoint.X - StartPoint.X) / Math.Pow(segmentsCount, 2) / 2
                Dim yStep = (EndPoint.Y - StartPoint.Y) / Math.Pow(segmentsCount, 2) / 2

                For i = 1 To segmentsCount

                    Dim center = New Point(startX + xStep * (2 * i * i - i) - boundsLeft, startY + yStep * (2 * i * i - i) - boundsTop)
                    newGeometry.Children.Add(New EllipseGeometry(center, Math.Max(2, Math.Abs(xStep) * i), Math.Max(2, Math.Abs(yStep) * i)))
                Next
                Return newGeometry
            End Function
        End Class
        ' << raddiagram-diagram-items-raddiagrams-features-connections-example_28_create_custom_connection-vb
    End Class
End Namespace
