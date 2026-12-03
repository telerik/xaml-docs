using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.UI;
using Telerik.Windows.Documents.UI.Layers;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class Performance : Window
    {
        public Performance()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-performance-block_1-cs
        class MyCustomUILayerBuilder : UILayersBuilder
        {
            protected override void BuildUILayersOverride(IUILayerContainer uiLayerContainer)
            {
                base.BuildUILayersOverride(uiLayerContainer);
                uiLayerContainer.UILayers.Remove(DefaultUILayers.TableCellBordersResizeLayer);
            }
        }
        // << radrichtextbox-performance-block_1-cs

    }
}