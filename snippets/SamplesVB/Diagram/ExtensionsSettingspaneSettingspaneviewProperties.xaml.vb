Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ExtensionsSettingspaneSettingspaneviewProperties
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-extensions-settingspane-settingspaneview-properties-example_1_creating_viewmodels-vb
        Public Class Model
            Inherits NodeViewModelBase
            Public Sub New()
                Visibility = Visibility.Collapsed
            End Sub
            Public Property Visibility As Visibility
        End Class

        Public Class Link
            Inherits LinkViewModelBase(Of NodeViewModelBase)
        End Class

        Public Class DiagramGraphSource
            Inherits ObservableGraphSourceBase(Of NodeViewModelBase, Link)
            Public Sub New()
                Dim shape1 As Model = New Model() With {
                    .Content = "Shape1",
                    .Position = New Point(100, 100),
                    .Visibility = Visibility.Visible
                }
                Dim shape2 As Model = New Model() With {
                    .Content = "Shape2",
                    .Position = New Point(300, 100)
                }

                AddNode(shape1)
                AddNode(shape2)
            End Sub
        End Class
        ' << raddiagram-extensions-settingspane-settingspaneview-properties-example_1_creating_viewmodels-vb

        ' >> raddiagram-extensions-settingspane-settingspaneview-properties-example_3_setting_graphsource_property-vb
        Public Sub SetGraphSource()
            Me.diagram.GraphSource = New DiagramGraphSource()
        End Sub
        ' << raddiagram-extensions-settingspane-settingspaneview-properties-example_3_setting_graphsource_property-vb




    End Class
End Namespace
