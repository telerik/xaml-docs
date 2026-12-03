using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ExtensionsToolbox : Window
    {
        public ExtensionsToolbox()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs
        public class MainViewModel
        {
            public HierarchicalGalleryItemsCollection GalleryItems { get; set; }

            public MainViewModel()
            {
                this.GalleryItems = new HierarchicalGalleryItemsCollection();
            }
        }
        // << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs
        class wrapperClass232
        {

            // >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs
            public class MainViewModel
            {
                public ObservableCollection<Gallery> GalleryItems { get; set; }

                public MainViewModel()
                {
                    this.GalleryItems = new ObservableCollection<Gallery>();
                    LoadData("Basic", "Flowchart", "Arrow", "Container");
                }

                private void LoadData(params string[] galleryNames)
                {
                    var allItems = new GalleryItemsCollection();

                    foreach (var galleryName in galleryNames)
                    {
                        var gallery = new Gallery { Header = galleryName };
                        foreach (var item in allItems.GetItemsByType(galleryName).ToArray())
                        {
                            gallery.Items.Add(item);
                        }
                        this.GalleryItems.Add(gallery);
                    }
                }
            }
            // << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs

        }


    }
    class WrapperClass2
    {
        // >> raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs
        public class MainViewModel
        {
            public ObservableCollection<Gallery> GalleryItems { get; set; }

            public MainViewModel()
            {
                this.GalleryItems = new ObservableCollection<Gallery>();
                LoadData("Basic");
            }

            private void LoadData(params string[] galleryNames)
            {
                var allItems = new GalleryItemsCollection();

                foreach (var galleryName in galleryNames)
                {
                    var gallery = new Gallery { Header = galleryName };
                    foreach (var item in allItems.GetItemsByType(galleryName).ToArray())
                    {
                        gallery.Items.Add(item);
                    }
                    this.GalleryItems.Add(gallery);
                }
            }
        }
        // << raddiagram-extensions-toolbox-raddiagramtoolbox_overview-cs
    }

    class WrapperClass3
    {


        // >> raddiagram-extensions-toolbox-raddiagramtoolbox_with_basic_shapes_gallery-cs
        public class MyShape
        {
            public Geometry Geometry { get; set; }
            public string Header { get; set; }
        }
        public class MyGallery
        {
            public string Header { get; set; }
            public ObservableCollection<MyShape> Shapes { get; set; }
            public MyGallery()
            {
                this.Shapes = new ObservableCollection<MyShape>();
            }
        }
        public class MainViewModel
        {
            public ObservableCollection<MyGallery> Items { get; set; }
            public MainViewModel()
            {
                this.Items = new ObservableCollection<MyGallery>();
                //create and populate the first custom gallery
                MyGallery firstGallery = new MyGallery { Header = "First Gallery" };
                firstGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 1.1",
                    Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.CloudShape)
                });
                firstGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 1.2",
                    Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.EllipseShape)
                });
                firstGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 1.3",
                    Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.HexagonShape)
                });
                firstGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 1.4",
                    Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.PentagonShape)
                });
                firstGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 1.5",
                    Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.RightTriangleShape)
                });
                this.Items.Add(firstGallery);

                //create and populate the second custom gallery
                MyGallery secondGallery = new MyGallery { Header = "Second Gallery" };
                secondGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 2.1",
                    Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.CardShape)
                });
                secondGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 2.2",
                    Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.Database1Shape)
                });
                secondGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 2.3",
                    Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.CollateShape)
                });
                secondGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 2.4",
                    Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.DataShape)
                });
                secondGallery.Shapes.Add(new MyShape
                {
                    Header = "Shape 2.5",
                    Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.DisplayShape)
                });
                this.Items.Add(secondGallery);
            }
        }
        // << raddiagram-extensions-toolbox-raddiagramtoolbox_with_basic_shapes_gallery-cs

    }
}