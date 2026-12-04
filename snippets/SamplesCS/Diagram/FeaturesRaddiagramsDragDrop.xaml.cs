using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.DragDrop;
using System.Collections.Generic;
using Telerik.Windows.Diagrams.Core;
using System;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRaddiagramsDragDrop : Window
    {
        public FeaturesRaddiagramsDragDrop()
        {
            this.InitializeComponent();
            // >> raddiagram-features-raddiagrams-drag-drop-block_2-cs
            xDiagram.AllowDrop = true;
            // << raddiagram-features-raddiagrams-drag-drop-block_2-cs
        }



        // >> raddiagram-features-raddiagrams-drag-drop-block_5-cs

        public void AddEventHandler()
        {
            DragDropManager.AddDragInitializeHandler(xListBox, OnDragInitialize);
        }

        //ListBox OnDragInitialize method implementation
        private void OnDragInitialize(object sender, DragInitializeEventArgs args)
        {
            args.AllowedEffects = DragDropEffects.All;
            RadDiagramShape draggedShape = (args.OriginalSource as ListBoxItem).Content as RadDiagramShape;
            List<RadDiagramShape> shapes = new List<RadDiagramShape>();
            shapes.Add(draggedShape);
            SerializationInfo serializaedInfo = SerializationService.Default.SerializeItems(shapes);
            args.Data = serializaedInfo;
        }
        // << raddiagram-features-raddiagrams-drag-drop-block_5-cs

        // >> raddiagram-features-raddiagrams-drag-drop-block_7-cs
        public void DragDropExample()
        {
            InitializeComponent();
            DragDropManager.AddDragInitializeHandler(xListBox, OnDragInitialize2);
        }

        //ListBox OnDragInitialize method implementation
        private void OnDragInitialize2(object sender, DragInitializeEventArgs args)
        {
            args.AllowedEffects = DragDropEffects.All;
            RadDiagramShape draggedShape = args.OriginalSource as RadDiagramShape;
            List<RadDiagramShape> shapes = new List<RadDiagramShape>();
            shapes.Add(draggedShape);
            SerializationInfo serializaedInfo = SerializationService.Default.SerializeItems(shapes);
            args.Data = serializaedInfo;
        }
        // << raddiagram-features-raddiagrams-drag-drop-block_7-cs



        // >> raddiagram-features-raddiagrams-drag-drop-block_11-cs
        public void AddDragInitializingEventHandler()
        {
            DragDropManager.AddDragInitializeHandler(xListBox, OnDragInitialize3);
        }

        //ListBox OnDragInitialize method implementation
        private void OnDragInitialize3(object sender, DragInitializeEventArgs args)
        {
            args.AllowedEffects = DragDropEffects.All;
            args.Data = ((FrameworkElement)args.OriginalSource).DataContext;
            args.DragVisual = new ContentControl { Content = args.Data, ContentTemplate = this.Resources["ApplicationTemplate"] as DataTemplate };
        }
        // << raddiagram-features-raddiagrams-drag-drop-block_11-cs

        // >> raddiagram-features-raddiagrams-drag-drop-block_13-cs
        public void AddDropEventHandler()
        {
            DragDropManager.AddDropHandler(this.xDiagram, OnDiagramDrop);
        }

        private void OnDiagramDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            e.Handled = true;
            RadDiagramShape shape = new RadDiagramShape();
            ApplicationInfo draggedData = (e.Data as DataObject).GetData(typeof(ApplicationInfo)) as ApplicationInfo;
            shape.Content = draggedData != null ? draggedData.Name : e.Data.ToString();
            var currentPosition = xDiagram.GetTransformedPoint(e.GetPosition(xDiagram));
            shape.Position = new Point(currentPosition.X, currentPosition.Y);

            this.xDiagram.AddShape(shape);
        }
        // << raddiagram-features-raddiagrams-drag-drop-block_13-cs
    }
    // >> raddiagram-features-raddiagrams-drag-drop-block_8-cs
    public class ApplicationInfo
    {
        public Double Price
        {
            get;
            set;
        }

        public String IconPath
        {
            get;
            set;
        }

        public String Name
        {
            get;
            set;
        }

        public String Author
        {
            get;
            set;
        }
    }
    public class MainViewModel
    {
        private ObservableCollection<ApplicationInfo> allApplications = GenerateApplicationInfos();

        public ObservableCollection<ApplicationInfo> AllApplications
        {
            get
            {
                return this.allApplications;
            }
            set
            {
                this.allApplications = value;
            }
        }

        public static ObservableCollection<ApplicationInfo> GenerateApplicationInfos()
        {
            ObservableCollection<ApplicationInfo> result = new ObservableCollection<ApplicationInfo>();

            ApplicationInfo info1 = new ApplicationInfo();
            info1.Name = "Large Collider";
            info1.Author = "C.E.R.N.";
            info1.IconPath = @"Images/Atom.png";
            result.Add(info1);

            ApplicationInfo info2 = new ApplicationInfo();
            info2.Name = "Paintbrush";
            info2.Author = "Imagine Inc.";
            info2.IconPath = @"Images/Brush.png";
            result.Add(info2);

            ApplicationInfo info3 = new ApplicationInfo();
            info3.Name = "Lively Calendar";
            info3.Author = "Control AG";
            info3.IconPath = @"Images/CalendarEvents.png";
            result.Add(info3);

            ApplicationInfo info4 = new ApplicationInfo();
            info4.Name = "Fire Burning ROM";
            info4.Author = "The CD Factory";
            info4.IconPath = @"Images/CDBurn.png";
            result.Add(info4);

            ApplicationInfo info5 = new ApplicationInfo();
            info5.Name = "Fav Explorer";
            info5.Author = "Star Factory";
            info5.IconPath = @"Images/favorites.png";
            result.Add(info5);

            return result;
        }
    }
    // << raddiagram-features-raddiagrams-drag-drop-block_8-cs
}