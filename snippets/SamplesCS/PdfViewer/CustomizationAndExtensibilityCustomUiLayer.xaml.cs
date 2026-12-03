using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Documents.Fixed.UI.Layers;
using System.Windows.Controls;
using Telerik.Windows.Documents.Fixed.UI.Extensibility;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class CustomizationAndExtensibilityCustomUiLayer : Window
    {
        public CustomizationAndExtensibilityCustomUiLayer()
        {
            this.InitializeComponent();
        }

        // >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_1-cs
        public class AddTextUILayer : IUILayer
        {
            public Canvas UIElement => throw new NotImplementedException();

            public string Name => throw new NotImplementedException();

            public void Clear()
            {
                throw new NotImplementedException();
            }

            public void Initialize(UILayerInitializeContext context)
            {
                throw new NotImplementedException();
            }

            public void Update(UILayerUpdateContext context)
            {
                throw new NotImplementedException();
            }
        }
        // << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_1-cs

        // >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_2-cs
        public class CustomUILayersBuilder : UILayersBuilder
        {
            protected override void BuildUILayersOverride(IUILayerContainer uiLayerContainer)
            {
                base.BuildUILayersOverride(uiLayerContainer);

                uiLayerContainer.UILayers.AddAfter(DefaultUILayers.ContentElementsUILayer, new AddTextUILayer());
            }
        }
        // << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_2-cs

        // >> radpdfviewer-customization-and-extensibility-custom-ui-layer-block_3-cs
        public void RegisterLayer()
        {
            ExtensibilityManager.RegisterLayersBuilder(new CustomUILayersBuilder());
        }
        // << radpdfviewer-customization-and-extensibility-custom-ui-layer-block_3-cs

    }
}