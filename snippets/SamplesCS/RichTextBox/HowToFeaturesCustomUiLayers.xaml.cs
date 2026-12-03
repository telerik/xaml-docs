using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.UI;
using Telerik.Windows.Documents.UI.Layers;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class HowToFeaturesCustomUiLayers : Window
    {
        public HowToFeaturesCustomUiLayers()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox editor = new RadRichTextBox();

        public class MyCustomLayer : DecorationUILayerBase
        {
            private readonly string customLayerName = "CustomLayer";

        // >> radrichtextbox-how-to-features-custom-ui-layers-block_1-cs
        public override void UpdateUIViewPortOverride(UILayerUpdateContext context)
// << radrichtextbox-how-to-features-custom-ui-layers-block_1-cs
        {
            throw new System.NotImplementedException();
        }

        // >> radrichtextbox-how-to-features-custom-ui-layers-block_2-cs
    public override string Name
        {
            get
            {
                return this.customLayerName;
            }
        }
        // << radrichtextbox-how-to-features-custom-ui-layers-block_2-cs
        }

        // >> radrichtextbox-how-to-features-custom-ui-layers-block_3-cs
        [CustomUILayersBuilder]
        public class CustomLayersBuilder : UILayersBuilder
// << radrichtextbox-how-to-features-custom-ui-layers-block_3-cs
        {

        // >> radrichtextbox-how-to-features-custom-ui-layers-block_5-cs
        protected override void BuildUILayersOverride(IUILayerContainer uiLayerContainer)
        {
            uiLayerContainer.UILayers.AddAfter(DefaultUILayers.HighlightDecoration, new MyCustomLayer());
        }
        // << radrichtextbox-how-to-features-custom-ui-layers-block_5-cs
        }

        private void SetCustomLayersBuilder()
        {
// >> radrichtextbox-how-to-features-custom-ui-layers-block_4-cs
	this.editor.UILayersBuilder = new CustomLayersBuilder();
        // << radrichtextbox-how-to-features-custom-ui-layers-block_4-cs
        }

    }
}