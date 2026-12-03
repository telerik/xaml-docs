Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsMvvm
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-raddiagrams-mvvm-example_1_creating_viewmodel-vb
        Public Class DiagramViewModel
            Inherits GraphSourceBase(Of NodeViewModelBase, LinkViewModelBase(Of NodeViewModelBase))
            Public Sub New()
                Dim first = New NodeViewModelBase With {
    .Content = "First item",
    .Position = New Point(50, 100)
}
                Dim second = New NodeViewModelBase With {
    .Content = "Second item",
    .Position = New Point(150, 100),
    .RotationAngle = 45
}
                Dim third = New NodeViewModelBase With {
    .Content = "Third item",
    .Position = New Point(250, 100)
}
                AddNode(first)
                AddNode(second)
                AddNode(third)
                AddLink(New LinkViewModelBase(Of NodeViewModelBase)(first, second))
                AddLink(New LinkViewModelBase(Of NodeViewModelBase)(second, third))
            End Sub
        End Class
        ' << raddiagram-howto-raddiagrams-mvvm-example_1_creating_viewmodel-vb

        Private Sub SetGraphSource()
            ' >> raddiagram-howto-raddiagrams-mvvm-example_4_setting_the_graphsource_property-vb
            Me.xDiagram.GraphSource = New DiagramViewModel()
            ' << raddiagram-howto-raddiagrams-mvvm-example_4_setting_the_graphsource_property-vb
        End Sub

        ' >> raddiagram-howto-raddiagrams-mvvm-example_5_creating_viewmodels-vb
        Public Class Brand
            Inherits ContainerNodeViewModelBase(Of Object)
        End Class
        Public Class Model
            Inherits NodeViewModelBase

        End Class
        Public Class Link
            Inherits LinkViewModelBase(Of NodeViewModelBase)

        End Class
        Public Class CarsGraphSource
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, Link)
            Public Sub New()
                Dim vwGroup As Brand = New Brand() With {
                    .Content = "Volkswagen Group",
                    .Position = New Point(250, 100)
                }

                Dim bentley As Brand = New Brand() With {
                    .Content = "Bentley",
                    .Position = New Point(250, 100)
                }
                Dim continental As Model = New Model() With {
                    .Content = "Continental GT",
                    .Position = New Point(250, 100)
                }
                bentley.AddItem(continental)
                vwGroup.AddItem(bentley)

                Dim bugatti As Brand = New Brand() With {
                    .Content = "Bugatti",
                    .Position = New Point(475, 100)
                }
                Dim veyron As Model = New Model() With {
                    .Content = "Bugatti Veyron",
                    .Position = New Point(475, 100)
                }
                bugatti.AddItem(veyron)
                vwGroup.AddItem(bugatti)

                Dim vw As Brand = New Brand() With {
                    .Content = "Volkswagen",
                    .Position = New Point(220, 400)
                }
                Dim polo As Model = New Model() With {
                    .Content = "Polo",
                    .Position = New Point(220, 400)
                }
                Dim golf As Model = New Model() With {
                    .Content = "Golf",
                    .Position = New Point(340, 400)
                }
                Dim passat As Model = New Model() With {
                    .Content = "Passat",
                    .Position = New Point(240, 460)
                }
                vw.AddItem(polo)
                vw.AddItem(golf)
                vw.AddItem(passat)
                Dim groupToVw As Link = New Link() With {
                    .Content = "Owns",
                    .Source = vwGroup,
                    .Target = vw
                }

                Dim audi As Brand = New Brand() With {
                    .Content = "Audi",
                    .Position = New Point(520, 400)
                }
                Dim r8 As Model = New Model() With {
                    .Content = "R8",
                    .Position = New Point(520, 400)
                }
                Dim a4 As Model = New Model() With {
                    .Content = "A4",
                    .Position = New Point(640, 400)
                }
                Dim a6 As Model = New Model() With {
                    .Content = "A6",
                    .Position = New Point(540, 460)
                }
                audi.AddItem(r8)
                audi.AddItem(a4)
                audi.AddItem(a6)
                Dim groupToAudi As Link = New Link() With {
                    .Content = "Owns",
                    .Source = vwGroup,
                    .Target = audi
                }

                AddNode(vw)
                AddNode(audi)
                AddNode(vwGroup)

                AddLink(groupToVw)
                AddLink(groupToAudi)
            End Sub
        End Class
        ' << raddiagram-howto-raddiagrams-mvvm-example_5_creating_viewmodels-vb

        ' >> raddiagram-howto-raddiagrams-mvvm-example_8_setting_graphsource_property-vb
        Public Sub Example()
            Me.InitializeComponent()
            Me.diagram.GraphSource = New CarsGraphSource()
        End Sub
        ' << raddiagram-howto-raddiagrams-mvvm-example_8_setting_graphsource_property-vb

        ' >> raddiagram-howto-raddiagrams-mvvm-example_10_creating_string_sourceconnectorposition_and_targetconnectorposition_properties-vb
        Public Class Link2
            Inherits LinkViewModelBase(Of NodeViewModelBase)
            Public Sub New()
                SourceConnectionName = ConnectorPosition.Auto
                TargetConnectionName = ConnectorPosition.Auto
            End Sub

            Private _sourceConnectionName As String
            Public Property SourceConnectionName As String
                Get
                    Return _sourceConnectionName
                End Get
                Set(value As String)
                    _sourceConnectionName = value
                    MyBase.OnPropertyChanged("SourceConnectionName")
                End Set
            End Property

            Private _targetConnectionName As String
            Public Property TargetConnectionName As String
                Get
                    Return _targetConnectionName
                End Get
                Set(value As String)
                    _targetConnectionName = value
                    MyBase.OnPropertyChanged("TargetConnectionName")
                End Set
            End Property
        End Class
        ' << raddiagram-howto-raddiagrams-mvvm-example_10_creating_string_sourceconnectorposition_and_targetconnectorposition_properties-vb
    End Class
End Namespace
