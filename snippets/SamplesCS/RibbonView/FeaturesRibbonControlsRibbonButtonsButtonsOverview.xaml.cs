using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RibbonView
{
    public partial class FeaturesRibbonControlsRibbonButtonsButtonsOverview : Window
    {
        public FeaturesRibbonControlsRibbonButtonsButtonsOverview()
        {
            this.InitializeComponent();
        }

        // >> radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_3-cs
        private void RadRibbonButton_Click(object sender, RoutedEventArgs e)
        {
            //place your custom logic here.
        }
        // << radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_3-cs
    }

    // >> radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_5-cs
    public partial class RibbonButtonsSample : UserControl
    {
        public static readonly RoutedUICommand EquationCommand = new RoutedUICommand(
            "Equation",
            "EquationCommand",
            typeof(RibbonButtonsSample));
        public RibbonButtonsSample()
        {
            CommandManager.AddExecutedHandler(this, this.OnExecuted);
            CommandManager.AddCanExecuteHandler(this, this.OnCanExecute);
        }
        private void OnExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            var LayoutRoot = (sender as RadRibbonButton).ParentOfType<Grid>();
            LayoutRoot.Background = new SolidColorBrush(Colors.Blue);
        }
        private void OnCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }
    }
    // << radribbonview-features-ribbon-controls-ribbon-buttons-buttons-overview-block_5-cs

}