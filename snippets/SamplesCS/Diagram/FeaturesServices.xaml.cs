using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Diagrams.Core;
using static WpfApplication.SamplesCS.DiagramCodeSnippets.HowtoHowtoExcludeShapesFromSerialization;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesServices : Window
    {
        RadDiagram xDiagram;
        public FeaturesServices()
        {
            this.InitializeComponent();
            // >> raddiagram-features-services-block_1-cs
            xDiagram.ServiceLocator.RegisterDefaultServices();
            // << raddiagram-features-services-block_1-cs

            // >> raddiagram-features-services-block_2-cs
            xDiagram.ServiceLocator.GetService<IResizingService>();
            // << raddiagram-features-services-block_2-cs

            // >> raddiagram-features-services-block_4-cs
            xDiagram.ServiceLocator.Register<ISerializationService>(new CustomSerializationService(this.xDiagram));
            xDiagram.ServiceLocator.Register<IDataTransferService>(new DataTransferService(this.xDiagram));
            // << raddiagram-features-services-block_4-cs
        }



        // >> raddiagram-features-services-block_3-cs
        public class CustomResizingService : ResizingService
        {
            public CustomResizingService(IGraphInternal graph) : base(graph)
            {
            }
        }
        public void RegisterService()
        {
            xDiagram.ServiceLocator.Register<IResizingService>(new CustomResizingService(this.xDiagram));
        }
        // << raddiagram-features-services-block_3-cs

    }
}