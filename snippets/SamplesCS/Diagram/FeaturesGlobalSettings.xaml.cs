using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesGlobalSettings : Window
    {
        public FeaturesGlobalSettings()
        {
            this.InitializeComponent();
            // >> raddiagram-features-global-settings-example_1_setting_diagram_constants-cs
            DiagramConstants.MinimumZoom = 0.5;
            DiagramConstants.MaximumZoom = 4;
            DiagramConstants.StartDragDelta = 10;
            // << raddiagram-features-global-settings-example_1_setting_diagram_constants-cs
        }


    }
}