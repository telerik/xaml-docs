Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams.Extensions
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class ExtensionsToolbox
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb
        Public Class MainViewModel
            Public Property GalleryItems As HierarchicalGalleryItemsCollection

            Public Sub New()
                GalleryItems = New HierarchicalGalleryItemsCollection()
            End Sub
        End Class
        ' << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb
        Friend Class wrapperClass232

            ' >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb
            Public Class MainViewModel
                Public Property GalleryItems As ObservableCollection(Of Gallery)

                Public Sub New()
                    GalleryItems = New ObservableCollection(Of Gallery)()
                    LoadData("Basic", "Flowchart", "Arrow", "Container")
                End Sub

                Private Sub LoadData(ParamArray galleryNames As String())
                    Dim allItems = New GalleryItemsCollection()

                    For Each galleryName In galleryNames
                        Dim gallery = New Gallery With {
                            .Header = galleryName
                        }
                        For Each item In allItems.GetItemsByType(galleryName).ToArray()
                            gallery.Items.Add(item)
                        Next
                        GalleryItems.Add(gallery)
                    Next
                End Sub
            End Class
            ' << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb

        End Class


    End Class
    Friend Class WrapperClass2
        ' >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb
        Public Class MainViewModel
            Public Property GalleryItems As ObservableCollection(Of Gallery)

            Public Sub New()
                GalleryItems = New ObservableCollection(Of Gallery)()
                LoadData("Basic")
            End Sub

            Private Sub LoadData(ParamArray galleryNames As String())
                Dim allItems = New GalleryItemsCollection()

                For Each galleryName In galleryNames
                    Dim gallery = New Gallery With {
                        .Header = galleryName
                    }
                    For Each item In allItems.GetItemsByType(galleryName).ToArray()
                        gallery.Items.Add(item)
                    Next
                    GalleryItems.Add(gallery)
                Next
            End Sub
        End Class
        ' << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-vb
    End Class

    Friend Class WrapperClass3


        ' >> raddiagram-extensions-toolbox-raddiagramtoolbox_with_basic_shapes_gallery-vb
        Public Class MyShape
            Public Property Geometry As Geometry
            Public Property Header As String
        End Class
        Public Class MyGallery
            Public Property Header As String
            Public Property Shapes As ObservableCollection(Of MyShape)
            Public Sub New()
                Shapes = New ObservableCollection(Of MyShape)()
            End Sub
        End Class
        Public Class MainViewModel
            Public Property Items As ObservableCollection(Of MyGallery)
            Public Sub New()
                Items = New ObservableCollection(Of MyGallery)()
                'create and populate the first custom gallery
                Dim firstGallery As MyGallery = New MyGallery With {
                    .Header = "First Gallery"
                }
                firstGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 1.1",
    .Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.CloudShape)
})
                firstGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 1.2",
    .Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.EllipseShape)
})
                firstGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 1.3",
    .Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.HexagonShape)
})
                firstGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 1.4",
    .Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.PentagonShape)
})
                firstGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 1.5",
    .Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.RightTriangleShape)
})
                Items.Add(firstGallery)

                'create and populate the second custom gallery
                Dim secondGallery As MyGallery = New MyGallery With {
                    .Header = "Second Gallery"
                }
                secondGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 2.1",
    .Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.CardShape)
})
                secondGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 2.2",
    .Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.Database1Shape)
})
                secondGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 2.3",
    .Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.CollateShape)
})
                secondGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 2.4",
    .Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.DataShape)
})
                secondGallery.Shapes.Add(New MyShape With {
    .Header = "Shape 2.5",
    .Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.DisplayShape)
})
                Items.Add(secondGallery)
            End Sub
        End Class
        ' << raddiagram-extensions-toolbox-raddiagramtoolbox_with_basic_shapes_gallery-vb

    End Class
End Namespace
