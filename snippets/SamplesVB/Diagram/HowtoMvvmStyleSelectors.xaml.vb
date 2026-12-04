Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports WpfApplication.SamplesCS.DiagramCodeSnippets.HowtoMvvmStyleSelectors

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoMvvmStyleSelectors
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-mvvm-style-selectors-block_1-vb     

        Public Class EllipseNode
            Inherits NodeViewModelBase
            Public Property Type As EllipseNodeType
        End Class

        Public Enum EllipseNodeType
            Start
            [End]
        End Enum

        Public Class RectangleNode
            Inherits NodeViewModelBase
            Public Property Description As String
        End Class

        Public Class DecisionNode
            Inherits NodeViewModelBase
            Public Property Content As String
        End Class
        ' << raddiagram-howto-mvvm-style-selectors-block_1-vb


        Friend Class WrapperClass333
            ' >> raddiagram-howto-mvvm-style-selectors-block_3-vb
            Public Class GraphSource
                Inherits ObservableGraphSourceBase(Of NodeViewModelBase, Link)
            End Class
            ' << raddiagram-howto-mvvm-style-selectors-block_3-vb
        End Class
        ' >> raddiagram-howto-mvvm-style-selectors-block_4-vb
        Public Class GraphSource
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, Link)
            Public Sub PopulateGraphSource()
                'Add Nodes
                Dim processNode1 As RectangleNode = New RectangleNode() With {
    .Position = New Point(160, 280),
    .Description = "Process 1"
}
                AddNode(processNode1)
                Dim processNode2 As RectangleNode = New RectangleNode() With {
    .Position = New Point(644, 280),
    .Description = "Process 2.1"
}
                AddNode(processNode2)
                Dim processNode3 As RectangleNode = New RectangleNode() With {
    .Position = New Point(644, 420),
    .Description = "Process 2.2"
}
                AddNode(processNode3)
                Dim processNode4 As RectangleNode = New RectangleNode() With {
    .Position = New Point(644, 140),
    .Description = "Process 2.3"
}
                AddNode(processNode4)
                Dim processNode5 As RectangleNode = New RectangleNode() With {
    .Position = New Point(880, 280),
    .Description = "Process 3"
}
                AddNode(processNode5)
                Dim processNode6 As RectangleNode = New RectangleNode() With {
    .Position = New Point(420, 420),
    .Description = "Process A"
}
                AddNode(processNode6)
                Dim processNode7 As RectangleNode = New RectangleNode() With {
    .Position = New Point(160, 420),
    .Description = "Process B"
}
                AddNode(processNode7)

                Dim decisionNode As DecisionNode = New DecisionNode() With {
    .Position = New Point(420, 280),
    .Content = "condition"
}
                AddNode(decisionNode)
                Dim endNode As EllipseNode = New EllipseNode() With {
    .Position = New Point(1100, 300),
    .Type = EllipseNodeType.End
}
                AddNode(endNode)
                Dim startNode As EllipseNode = New EllipseNode() With {
    .Position = New Point(60, 300),
    .Type = EllipseNodeType.Start,
    .Content = "Start"
}
                AddNode(startNode)

                'Add Links
                AddLink(New Link(startNode, processNode1) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode1, decisionNode) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(decisionNode, processNode2) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode2, processNode3) With {
                    .Type = LinkType.Normal
                })
                AddLink(New Link(processNode2, processNode4) With {
                    .Type = LinkType.Normal
                })
                AddLink(New Link(processNode2, processNode5) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode3, processNode5) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode4, processNode5) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode5, endNode) With {
                    .Type = LinkType.LeftToRight
                })
                AddLink(New Link(processNode6, decisionNode) With {
                    .Type = LinkType.RightToLeft
                })
                AddLink(New Link(processNode7, processNode6) With {
                    .Type = LinkType.RightToLeft
                })
                AddLink(New Link(processNode1, processNode7) With {
                    .Type = LinkType.RightToLeft
                })
            End Sub
        End Class
        ' << raddiagram-howto-mvvm-style-selectors-block_4-vb



        ' >> raddiagram-howto-mvvm-style-selectors-block_6-vb
        Public Sub SetDiagramSource()
            Dim DiagramSource As GraphSource = New GraphSource()
            DiagramSource.PopulateGraphSource()
            Me.xDiagram.GraphSource = DiagramSource
        End Sub
        ' << raddiagram-howto-mvvm-style-selectors-block_6-vb




    End Class
    ' >> raddiagram-howto-mvvm-style-selectors-block_9-vb
    Public Class LinkStyleSelector
        Inherits StyleSelector
        Public Property NormalLinkStyle As Style
        Public Property RightCapLinkStyle As Style
        Public Property LeftCapLinkStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Dim link As Link = TryCast(item, Link)
            If link Is Nothing Then
                Return MyBase.SelectStyle(item, container)
            Else
                Select Case link.Type
                    Case LinkType.RightToLeft
                        Return LeftCapLinkStyle
                    Case LinkType.LeftToRight
                        Return RightCapLinkStyle
                    Case LinkType.Normal
                        Return NormalLinkStyle
                    Case Else
                        Return MyBase.SelectStyle(item, container)
                End Select
            End If
        End Function
    End Class
    ' << raddiagram-howto-mvvm-style-selectors-block_9-vb

    ' >> raddiagram-howto-mvvm-style-selectors-block_2-vb

    Public Class Link
        Inherits LinkViewModelBase(Of NodeViewModelBase)
        Public Property Type As LinkType

        Public Sub New()
            MyBase.New()
        End Sub

        Public Sub New(source As NodeViewModelBase, target As NodeViewModelBase)
            MyBase.New(source, target)
        End Sub
    End Class

    Public Enum LinkType
        RightToLeft
        LeftToRight
        Normal
    End Enum
    ' << raddiagram-howto-mvvm-style-selectors-block_2-vb

    ' >> raddiagram-howto-mvvm-style-selectors-block_7-vb
    Public Class NodeStyleSelector
        Inherits StyleSelector
        Public Property DecisionNodeStyle As Style
        Public Property StartNodeStyle As Style
        Public Property EndNodeStyle As Style
        Public Property RectangleNodeStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            If TypeOf item Is DecisionNode Then
                Return DecisionNodeStyle
            ElseIf TypeOf item Is RectangleNode Then
                Return RectangleNodeStyle
            ElseIf TypeOf item Is EllipseNode Then
                Select Case CType(item, EllipseNode).Type
                    Case EllipseNodeType.Start
                        Return StartNodeStyle
                    Case EllipseNodeType.End
                        Return EndNodeStyle
                    Case Else
                        Return MyBase.SelectStyle(item, container)
                End Select
            Else
                Return MyBase.SelectStyle(item, container)
            End If
        End Function
    End Class
    ' << raddiagram-howto-mvvm-style-selectors-block_7-vb
End Namespace
