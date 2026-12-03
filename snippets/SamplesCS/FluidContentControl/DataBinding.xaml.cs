using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.FluidContentControl
{
    public partial class DataBinding : Window
    {
        public DataBinding()
        {
            this.InitializeComponent();
            // >> radfluidcontentcontrol-data-binding-example_3_setting_up_the_model-cs


            FluidContentModel model = new FluidContentModel();
            model.SmallContent = "Small content";
            model.NormalContent = "Normal content";
            model.LargeContent = "Large content";
            model.State = FluidContentControlState.Normal;
            this.radFluidContentControl.DataContext = model;

            // << radfluidcontentcontrol-data-binding-example_3_setting_up_the_model-cs
            // >> radfluidcontentcontrol-data-binding-example_6_setting_up_the_control-cs
            this.gridPanel.DataContext = model;
            // << radfluidcontentcontrol-data-binding-example_6_setting_up_the_control-cs
        }
    }

    // >> radfluidcontentcontrol-data-binding-example_1_defining_the_model-cs
    public class FluidContentModel : ViewModelBase
    {
        private FluidContentControlState state;

        public FluidContentControlState State
        {
            get { return this.state; }
            set
            {
                this.state = value;
                this.OnPropertyChanged("State");
            }
        }

        public string SmallContent { get; set; }
        public string NormalContent { get; set; }
        public string LargeContent { get; set; }
    }
    // << radfluidcontentcontrol-data-binding-example_1_defining_the_model-cs
}