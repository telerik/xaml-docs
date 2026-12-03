using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.StepProgressBar
{
    public partial class DataBinding : Window
    {
        public DataBinding()
        {
            this.InitializeComponent();
        }

        // >> radstepprogressbar-data-binding-block_1-cs
        public class StepInfo
        {
            public string Text { get; set; }
            public string AdditionalText { get; set; }
        }

        public class MainViewModel : ViewModelBase
        {
            private StepInfo selectedStep;
            private Geometry stepShapeGeometry;

            public Geometry StepShapeGeometry
            {
                get { return stepShapeGeometry; }
                set
                {
                    stepShapeGeometry = value;
                    OnPropertyChanged("StepShapeGeometry");
                }
            }

            public ObservableCollection<StepInfo> Steps { get; set; }

            public StepInfo SelectedStep
            {
                get { return selectedStep; }
                set
                {
                    selectedStep = value;
                    OnPropertyChanged("SelectedStep");
                }
            }

            public MainViewModel()
            {
                Steps = new ObservableCollection<StepInfo>();
                Steps.Add(new StepInfo() { Text = "Your Cart", AdditionalText = "Step 1" });
                Steps.Add(new StepInfo() { Text = "Cart", AdditionalText = "Step 2" });
                Steps.Add(new StepInfo() { Text = "Payment", AdditionalText = "Step 3" });

                var geometry = new RectangleGeometry(new Rect(0, 0, 1, 1));
                geometry.Transform = new RotateTransform(45);
                StepShapeGeometry = geometry;
            }
        }
        // << radstepprogressbar-data-binding-block_1-cs



    }
    class MainWindow : Window
    {
        public void InitializeComponent()
        {

        }
        // >> radstepprogressbar-data-binding-block_3-cs
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
        // << radstepprogressbar-data-binding-block_3-cs
        class MainViewModel
        { }
    }
}