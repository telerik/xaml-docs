using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using System.ComponentModel;
using System.Windows.Data;
using System;
using Telerik.Windows.Controls.Map;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCustomizeDragging : Window
    {
        public HowtoCustomizeDragging()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-customize-dragging-block_2-cs
        public class MyDragging_Simple : DraggingService
        {
            public MyDragging_Simple(RadDiagram graph)
                : base(graph as IGraphInternal)
            {

            }
        }
        // << raddiagram-howto-customize-dragging-block_2-cs

        // >> raddiagram-howto-customize-dragging-block_3-cs
        public class MyDragging : DraggingService, INotifyPropertyChanged
        {
            private bool isRestrictedToBounds;
            private bool isOn;
            private bool useRotationBounds;

            public MyDragging(RadDiagram graph)
                : base(graph as IGraphInternal)
            {
                //initialize the properties of the service
                this.DragAllowedArea = Rect.Empty;
                this.IsOn = true;
                this.UseRotationBounds = true;
            }

            public event PropertyChangedEventHandler PropertyChanged;

            public Rect DragAllowedArea { get; set; }
            public bool IsRestrictedToBounds
            {
                get
                {
                    return this.isRestrictedToBounds;
                }
                set
                {
                    if (this.isRestrictedToBounds != value)
                    {
                        this.isRestrictedToBounds = value;
                        this.OnPropertyChanged("IsRestrictedToBounds");
                    }
                }
            }
            public bool UseRotationBounds
            {
                get
                {
                    return this.useRotationBounds;
                }
                set
                {
                    if (this.useRotationBounds != value)
                    {
                        this.useRotationBounds = value;
                        this.OnPropertyChanged("UseRotationBounds");
                    }
                }
            }
            public bool IsOn
            {
                get
                {
                    return this.isOn;
                }
                set
                {
                    if (this.isOn != value)
                    {
                        this.isOn = value;
                        this.OnPropertyChanged("IsOn");
                    }
                }
            }

            private void OnPropertyChanged(string name)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(name));
                }
            }
        }
        // << raddiagram-howto-customize-dragging-block_3-cs

        class WrapperClass3332323
        {
            public class MyDragging : DraggingService
            {
                private bool isRestrictedToBounds;
                private bool isOn;
                private bool useRotationBounds;


                public event PropertyChangedEventHandler PropertyChanged;

                public Rect DragAllowedArea { get; set; }
                public bool IsRestrictedToBounds
                {
                    get
                    {
                        return this.isRestrictedToBounds;
                    }
                    set
                    {
                        if (this.isRestrictedToBounds != value)
                        {
                            this.isRestrictedToBounds = value;
                            this.OnPropertyChanged("IsRestrictedToBounds");
                        }
                    }
                }
                public bool UseRotationBounds
                {
                    get
                    {
                        return this.useRotationBounds;
                    }
                    set
                    {
                        if (this.useRotationBounds != value)
                        {
                            this.useRotationBounds = value;
                            this.OnPropertyChanged("UseRotationBounds");
                        }
                    }
                }
                public bool IsOn
                {
                    get
                    {
                        return this.isOn;
                    }
                    set
                    {
                        if (this.isOn != value)
                        {
                            this.isOn = value;
                            this.OnPropertyChanged("IsOn");
                        }
                    }
                }

                public bool UseRotaitonBounds { get; }

                private void OnPropertyChanged(string name)
                {
                    if (this.PropertyChanged != null)
                    {
                        this.PropertyChanged(this, new PropertyChangedEventArgs(name));
                    }
                }

                // >> raddiagram-howto-customize-dragging-block_4-cs
                public override void Drag(Point newPoint)
                {
                    Point dragPoint = newPoint;
                    //if the mouse position during a drag operation should be restricted within the DragAllowedArea
                    if (this.DragAllowedArea != Rect.Empty && !this.DragAllowedArea.Contains(newPoint))
                    {
                        //calculate the proper position of the dragPoint
                        double X = dragPoint.X;
                        double Y = dragPoint.Y;
                        if (X > this.DragAllowedArea.Right)
                            X = this.DragAllowedArea.Right;
                        else if (X < this.DragAllowedArea.Left)
                            X = this.DragAllowedArea.Left;

                        if (Y > this.DragAllowedArea.Bottom)
                            Y = this.DragAllowedArea.Bottom;
                        else if (Y < this.DragAllowedArea.Top)
                            Y = this.DragAllowedArea.Top;

                        dragPoint = new Point(X, Y);
                    }
                }
                // << raddiagram-howto-customize-dragging-block_4-cs

                // >> raddiagram-howto-customize-dragging-block_5-cs
                private readonly RadDiagram diagram;

                //this method gets the bounds of the selected DiagramItems 
                private Rect GetSelectionBounds()
                {
                    if (this.UseRotaitonBounds)
                    {
                        //find the selection bounds after a rotation
                        Rect result = Rect.Empty;
                        foreach (var item in this.diagram.SelectedItems)
                        {
                            var container = this.diagram.ContainerGenerator.ContainerFromItem(item);
                            var shape = item as IShape;
                            if (shape != null)
                                result.Union(shape.ActualBounds);
                            else
                                result.Union(container.Bounds);
                        }

                        return result;
                    }
                    else
                    {
                        //or get the default selection bounds
                        return this.diagram.SelectionBounds;
                    }
                }
                // << raddiagram-howto-customize-dragging-block_5-cs

                // >> raddiagram-howto-customize-dragging-block_6-cs
                public MyDragging(RadDiagram graph)
                    : base(graph as IGraphInternal)
                {
                    this.diagram = graph;

                    this.DragAllowedArea = Rect.Empty;
                    this.IsOn = true;
                    this.UseRotaitonBounds = true;
                }
                // << raddiagram-howto-customize-dragging-block_6-cs


            }
            class WrapClass
            {
                class MyDragging : DraggingService
                {
                    private bool isRestrictedToBounds;
                    private bool isOn;
                    private bool useRotationBounds;
                    private Point lastPoint;

                    public event PropertyChangedEventHandler PropertyChanged;

                    public Rect DragAllowedArea { get; set; }
                    public bool IsRestrictedToBounds
                    {
                        get
                        {
                            return this.isRestrictedToBounds;
                        }
                        set
                        {
                            if (this.isRestrictedToBounds != value)
                            {
                                this.isRestrictedToBounds = value;
                                this.OnPropertyChanged("IsRestrictedToBounds");
                            }
                        }
                    }
                    public bool UseRotationBounds
                    {
                        get
                        {
                            return this.useRotationBounds;
                        }
                        set
                        {
                            if (this.useRotationBounds != value)
                            {
                                this.useRotationBounds = value;
                                this.OnPropertyChanged("UseRotationBounds");
                            }
                        }
                    }
                    public bool IsOn
                    {
                        get
                        {
                            return this.isOn;
                        }
                        set
                        {
                            if (this.isOn != value)
                            {
                                this.isOn = value;
                                this.OnPropertyChanged("IsOn");
                            }
                        }
                    }

                    public bool UseRotaitonBounds { get; }

                    private void OnPropertyChanged(string name)
                    {
                        if (this.PropertyChanged != null)
                        {
                            this.PropertyChanged(this, new PropertyChangedEventArgs(name));
                        }
                    }
                    public MyDragging(IGraphInternal graph) : base(graph)
                    {
                    }
                    // >> raddiagram-howto-customize-dragging-block_7-cs
                    public override void Drag(Point newPoint)
                    {
                        Point dragPoint = newPoint;
                        if (this.IsRestrictedToBounds)
                        {
                            //get the bounds of the selected RadDiagramItems
                            var selectionBounds = this.GetSelectionBounds();
                            //find the drag offset by comparing the coordinates of the last and the new drag position 
                            var offset = new Vector(newPoint.X - this.lastPoint.X, newPoint.Y - this.lastPoint.Y);
                            //calculate the new bounds of the dragged selected items
                            var newBounds = new Rect(selectionBounds.X + offset.X, selectionBounds.Y + offset.Y, selectionBounds.Width, selectionBounds.Height);

                            //if there is no predefined draggable area or 
                            //if the bounds of the dragged selected items are within the predefined draggable area
                            //invoke the default implementation of the DraggingService Drag() method
                            if (this.DragAllowedArea == Rect.Empty || this.DragAllowedArea.Contains(newBounds))
                            {
                                base.Drag(newPoint);
                                this.lastPoint = dragPoint;
                                return;
                            }

                            //if the bounds of the selected items is outside the bounds of the draggable area, 
                            //recalculate the coordinates of the drag point to make sure the bounds of the selected items is inside the draggable area 
                            if (this.DragAllowedArea.Left > newBounds.Left)
                                dragPoint = new Point(dragPoint.X - (newBounds.Left - this.DragAllowedArea.Left), dragPoint.Y);
                            else if (this.DragAllowedArea.Right < newBounds.Right)
                                dragPoint = new Point(dragPoint.X - (newBounds.Right - this.DragAllowedArea.Right), dragPoint.Y);

                            if (this.DragAllowedArea.Top > newBounds.Top)
                                dragPoint = new Point(dragPoint.X, dragPoint.Y - (newBounds.Top - this.DragAllowedArea.Top));
                            else if (this.DragAllowedArea.Bottom < newBounds.Bottom)
                                dragPoint = new Point(dragPoint.X, dragPoint.Y - (newBounds.Bottom - this.DragAllowedArea.Bottom));
                        }
                    }
                    // << raddiagram-howto-customize-dragging-block_7-cs

                    private MyLocation GetSelectionBounds()
                    {
                        throw new NotImplementedException();
                    }
                    class MyLocation
                    {
                        public double Height { get; internal set; }
                        public double Width { get; internal set; }
                        public double X { get; internal set; }
                        public double Y { get; internal set; }
                    }
                }
            }
        }


        class MyDraggingService : DraggingService
        {
            private bool isRestrictedToBounds;
            private bool isOn;
            private bool useRotationBounds;
            private Point lastPoint;

            public event PropertyChangedEventHandler PropertyChanged;
            private MyLocation GetSelectionBounds()
            {
                throw new NotImplementedException();
            }
            class MyLocation
            {
                public double Height { get; internal set; }
                public double Width { get; internal set; }
                public double X { get; internal set; }
                public double Y { get; internal set; }
            }
            public Rect DragAllowedArea { get; set; }
            public bool IsRestrictedToBounds
            {
                get
                {
                    return this.isRestrictedToBounds;
                }
                set
                {
                    if (this.isRestrictedToBounds != value)
                    {
                        this.isRestrictedToBounds = value;
                        this.OnPropertyChanged("IsRestrictedToBounds");
                    }
                }
            }
            public bool UseRotationBounds
            {
                get
                {
                    return this.useRotationBounds;
                }
                set
                {
                    if (this.useRotationBounds != value)
                    {
                        this.useRotationBounds = value;
                        this.OnPropertyChanged("UseRotationBounds");
                    }
                }
            }
            public bool IsOn
            {
                get
                {
                    return this.isOn;
                }
                set
                {
                    if (this.isOn != value)
                    {
                        this.isOn = value;
                        this.OnPropertyChanged("IsOn");
                    }
                }
            }

            public bool UseRotaitonBounds { get; }

            private void OnPropertyChanged(string name)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(name));
                }
            }

            public MyDraggingService(IGraphInternal graph) : base(graph)
            {
            }

            // >> raddiagram-howto-customize-dragging-block_8-cs
            public override void Drag(Point newPoint)
            {
                Point dragPoint = newPoint;

                if (this.IsOn)
                {
                    //if the actual bounds of the shape should be within the DragAllowedArea
                    if (this.IsRestrictedToBounds)
                    {
                        //get the bounds of the selected RadDiagramItems
                        var selectionBounds = this.GetSelectionBounds();
                        //find the drag offset by comparing the coordinates of the last and the new drag position 
                        var offset = new Vector(newPoint.X - this.lastPoint.X, newPoint.Y - this.lastPoint.Y);
                        //calculate the new bounds of the dragged selected items
                        var newBounds = new Rect(selectionBounds.X + offset.X, selectionBounds.Y + offset.Y, selectionBounds.Width, selectionBounds.Height);

                        //if there is no predefined draggable area or 
                        //if the bounds of the dragged selected items are within the predefined draggable area
                        //invoke the default implementation of the DraggingService Drag() method
                        if (this.DragAllowedArea == Rect.Empty || this.DragAllowedArea.Contains(newBounds))
                        {
                            base.Drag(newPoint);
                            this.lastPoint = dragPoint;
                            return;
                        }

                        //if the bounds of the selected items is outside the bounds of the draggable area, 
                        //recalculate the coordinates of the drag point to make sure the bounds of the selected items is inside the draggable area 
                        if (this.DragAllowedArea.Left > newBounds.Left)
                            dragPoint = new Point(dragPoint.X - (newBounds.Left - this.DragAllowedArea.Left), dragPoint.Y);
                        else if (this.DragAllowedArea.Right < newBounds.Right)
                            dragPoint = new Point(dragPoint.X - (newBounds.Right - this.DragAllowedArea.Right), dragPoint.Y);

                        if (this.DragAllowedArea.Top > newBounds.Top)
                            dragPoint = new Point(dragPoint.X, dragPoint.Y - (newBounds.Top - this.DragAllowedArea.Top));
                        else if (this.DragAllowedArea.Bottom < newBounds.Bottom)
                            dragPoint = new Point(dragPoint.X, dragPoint.Y - (newBounds.Bottom - this.DragAllowedArea.Bottom));
                    }
                    else
                    {
                        //if the mouse position during a drag operation should be restricted within the DragAllowedArea
                        if (this.DragAllowedArea != Rect.Empty && !this.DragAllowedArea.Contains(newPoint))
                        {
                            //calculate the proper position of the dragPoint
                            double X = dragPoint.X;
                            double Y = dragPoint.Y;
                            if (X > this.DragAllowedArea.Right)
                                X = this.DragAllowedArea.Right;
                            else if (X < this.DragAllowedArea.Left)
                                X = this.DragAllowedArea.Left;

                            if (Y > this.DragAllowedArea.Bottom)
                                Y = this.DragAllowedArea.Bottom;
                            else if (Y < this.DragAllowedArea.Top)
                                Y = this.DragAllowedArea.Top;

                            dragPoint = new Point(X, Y);
                        }
                    }
                }
                //invoke the base implementation of the DraggingService Drag() method with the calculated proper coordinates of the dragPoint  
                base.Drag(dragPoint);
                //update the lastPosition property to always keep track of the last drag position
                this.lastPoint = dragPoint;
            }
            // << raddiagram-howto-customize-dragging-block_8-cs

            // >> raddiagram-howto-customize-dragging-block_9-cs
            //override this method to get the coordinates of the point where the drag started
            public override void InitializeDrag(Point point)
            {
                this.lastPoint = point;
                base.InitializeDrag(point);
            }
            // << raddiagram-howto-customize-dragging-block_9-cs


        }
        // >> raddiagram-howto-customize-dragging-block_10-cs
        private MyDragging newDraggingService;

        public void Example()
        {
            this.InitializeNewServices();
        }

        private void InitializeNewServices()
        {
            //initialize MyDragging 
            this.newDraggingService = new MyDragging(this.diagram);
            //create a binding with Path=IsOn
            Binding binding = new Binding("IsOn");
            //use the newDraggingService as a source of the binding
            binding.Source = this.newDraggingService;
            binding.Mode = BindingMode.TwoWay;
            //apply the binding on the toggleDrag RadToggleButton
            this.toggleDrag.SetBinding(RadToggleButton.IsCheckedProperty, binding);

            //create a binding with Path=IsRestrictedToBounds
            binding = new Binding("IsRestrictedToBounds");
            //use the newDraggingService as a source of the binding
            binding.Source = this.newDraggingService;
            binding.Mode = BindingMode.TwoWay;
            //apply the binding on the IsRestrictedToBounds RadToggleButton
            this.IsRestrictedToBounds.SetBinding(RadToggleButton.IsCheckedProperty, binding);

            //create a binding with Path=UseRotaitonBounds
            binding = new Binding("UseRotaitonBounds");
            //use the newDraggingService as a source of the binding
            binding.Source = this.newDraggingService;
            binding.Mode = BindingMode.TwoWay;
            //apply the binding on the useRotaitonBounds RadToggleButton
            this.useRotaitonBounds.SetBinding(RadToggleButton.IsCheckedProperty, binding);
        }
        // << raddiagram-howto-customize-dragging-block_10-cs
        RadDiagram diagram;

        // >> raddiagram-howto-customize-dragging-block_11-cs
        public void RegisterService()
        {
            InitializeComponent();
            this.InitializeNewServices();
            this.diagram.ServiceLocator.Register<IDraggingService>(this.newDraggingService);
        }
        // << raddiagram-howto-customize-dragging-block_11-cs

        // >> raddiagram-howto-customize-dragging-block_13-cs
        private void SetRestrictRect(Rect rect)
        {
            if (this.newDraggingService != null)
                this.newDraggingService.DragAllowedArea = rect.InflateRect(-rect.Width / 4, -rect.Height / 4);
        }

        private void OnDiagramViewportChanged(object sender, PropertyEventArgs<Rect> e)
        {
            this.SetRestrictRect(e.NewValue);
            this.border.Width = (e.NewValue.Width / 2) * this.diagram.Zoom;
            this.border.Height = (e.NewValue.Height / 2) * this.diagram.Zoom;
        }
        // << raddiagram-howto-customize-dragging-block_13-cs
    }
}