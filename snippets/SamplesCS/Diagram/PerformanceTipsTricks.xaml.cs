using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class PerformanceTipsTricks : Window
    {
        public PerformanceTipsTricks()
        {
            this.InitializeComponent();
            // >> raddiagram-performance-tips-tricks-clear_the_raddiagram_cache-cs
            (this.xDiagram.ContainerGenerator as GenericContainerGenerator<Telerik.Windows.Controls.Diagrams.RadDiagramItem>).ClearCache();
            // << raddiagram-performance-tips-tricks-clear_the_raddiagram_cache-cs
        }


        RadDiagram xDiagram;
        // >> raddiagram-performance-tips-tricks-disabling_the_segmentationservice-cs
        public void MainWindow()
        {
            InitializeComponent();
            this.xDiagram.ServiceLocator.Register<ISegmentationService>(new CustomSegmentationService(this.xDiagram));
        }

        public class CustomSegmentationService : SegmentationService
        {
            public CustomSegmentationService(IGraphInternal graph) : base(graph)
            {
            }

            public override bool IsSegmentationEnabled => false;
        }
        // << raddiagram-performance-tips-tricks-disabling_the_segmentationservice-cs

        RadDiagram diagram;
        private object settings;
        // >> raddiagram-performance-tips-tricks-suppress_selection_while_pasting-cs
        MainViewModel viewModel;

        public void MainWindow2()
        {
            InitializeComponent();
            this.viewModel = new MainViewModel();
            this.diagram.GraphSource = this.viewModel.GraphSource;
        }
        private void LayoutButtonClicked(object sender, RoutedEventArgs e)
        {
            this.diagram.GraphSource = null;
            this.diagram.GraphSource = this.viewModel.GraphSource;

            // In a case you are using Diagram Layout
            this.SetLayoutRoots(); // custom method to set again the roots
            this.diagram.LayoutAsync(LayoutType.Tree, settings);
        }
        // << raddiagram-performance-tips-tricks-suppress_selection_while_pasting-cs

        void SetLayoutRoots()
        {

        }
        class MainViewModel
        {
            public IGraphSource GraphSource { get; set; }
        }
    }
}