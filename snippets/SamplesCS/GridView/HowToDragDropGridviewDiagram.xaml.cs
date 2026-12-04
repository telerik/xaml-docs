using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Controls.GridView;
using System.Windows.Controls;
using Telerik.Windows.DragDrop;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToDragDropGridviewDiagram : Window
    {
        public HowToDragDropGridviewDiagram()
        {
            this.InitializeComponent();
        }

        // >> radgridview-how-to-drag-drop-gridview-diagram-example_1_creating_viewmodels-cs
        public class Employee
        {
            public Employee(string firstName, string lastName)
            {
                this.FirstName = firstName;
                this.LastName = lastName;
            }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Name => FirstName + " " + LastName;
        }
        public class EmployeeGraphSource : ObservableGraphSourceBase<NodeViewModelBase, LinkViewModelBase<NodeViewModelBase>>
        {
        }
        public class MainViewModel
        {
            public EmployeeGraphSource EmployeeGraphSource { get; set; }
            public ObservableCollection<Employee> EmployeeData { get; set; }

            public MainViewModel()
            {
                EmployeeData = GetEmployee();
                EmployeeGraphSource = new EmployeeGraphSource();
            }

            private ObservableCollection<Employee> GetEmployee()
            {
                var data = new ObservableCollection<Employee>();
                data.Add(new Employee("Nancy", "Davolio"));
                data.Add(new Employee("Andrew", "Fuller"));
                data.Add(new Employee("Janet", "Leverling"));
                data.Add(new Employee("Margaret", "Peacock"));
                data.Add(new Employee("Steven", "Buchanan"));
                data.Add(new Employee("Michael", "Suyama"));
                data.Add(new Employee("Robert", "King"));
                data.Add(new Employee("Laura", "Callahan"));
                data.Add(new Employee("Anne", "Dodsworth"));
                return data;
            }
        }
        // << radgridview-how-to-drag-drop-gridview-diagram-example_1_creating_viewmodels-cs

        public class MainWindow
        {
            // >> radgridview-how-to-drag-drop-gridview-diagram-example_3_setting_datacontext-cs
            public MainWindow()
            {
                InitializeComponent();
                this.DataContext = new MainViewModel();
            }
            // << radgridview-how-to-drag-drop-gridview-diagram-example_3_setting_datacontext-cs

            public void InitializeComponent()
            {
            }

            public object DataContext { get; set; }
        }

        

        // >> radgridview-how-to-drag-drop-gridview-diagram-example_8_previewdrop_event_handler-cs
        private void RadDiagram_PreviewDrop(object sender, System.Windows.DragEventArgs e)
        {
            var droppedRow = e.Data.GetData(typeof(GridViewRow));
            var employee = (droppedRow as GridViewRow).DataContext as Employee;

            NodeViewModelBase node = new NodeViewModelBase();
            node.Position = e.GetPosition(this.xDiagram);
            node.Content = employee.FirstName + " " + employee.LastName;

            (this.DataContext as MainViewModel).EmployeeGraphSource.AddNode(node);
            (this.DataContext as MainViewModel).EmployeeData.Remove(employee);
        }
        // << radgridview-how-to-drag-drop-gridview-diagram-example_8_previewdrop_event_handler-cs
    }

    // >> radgridview-how-to-drag-drop-gridview-diagram-example_5_creating_custom_attached_property-cs
    public class DragDropBehavior
    {
        public static readonly DependencyProperty IsEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsEnabled",
                typeof(bool),
                typeof(DragDropBehavior),
                new PropertyMetadata(new PropertyChangedCallback(OnIsEnabledPropertyChanged)));

        public static bool GetIsEnabled(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsEnabledProperty);
        }

        public static void SetIsEnabled(DependencyObject obj, bool value)
        {
            obj.SetValue(IsEnabledProperty, value);
        }

        private static void OnIsEnabledPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            var gridView = dependencyObject as RadGridView;
            if (gridView != null)
            {
                DragDropManager.AddDragInitializeHandler(gridView, OnGridViewRowDragInitialize);
            }
        }

        private static void OnGridViewRowDragInitialize(object sender, DragInitializeEventArgs args)
        {
            args.AllowedEffects = DragDropEffects.All;
            args.DragVisualOffset = new Point(args.RelativeStartPoint.X, args.RelativeStartPoint.Y);
            var employee = (args.OriginalSource as FrameworkElement).DataContext as Employee;
            args.DragVisual = new TextBlock() { Margin = new Thickness(5), Background = Brushes.Bisque, Text = employee.Name };
        }

        public class Employee
        {
            public string Name { get; internal set; }
        }
    }
    // << radgridview-how-to-drag-drop-gridview-diagram-example_5_creating_custom_attached_property-cs
}