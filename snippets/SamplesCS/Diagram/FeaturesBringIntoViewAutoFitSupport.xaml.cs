using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesBringIntoViewAutoFitSupport : Window
    {
        public FeaturesBringIntoViewAutoFitSupport()
        {
            this.InitializeComponent();
            // >> raddiagram-features-bring-into-view-auto-fit-support-block_2-cs
            this.diagram.BringIntoView(new Rect(220, 180, 300, 100));
            // << raddiagram-features-bring-into-view-auto-fit-support-block_2-cs

            // >> raddiagram-features-bring-into-view-auto-fit-support-block_3-cs
            this.diagram.BringIntoView(this.diagramShape);
            // << raddiagram-features-bring-into-view-auto-fit-support-block_3-cs

            // >> raddiagram-features-bring-into-view-auto-fit-support-block_4-cs
            this.diagram.BringIntoView(new Point(200, 160));
            // << raddiagram-features-bring-into-view-auto-fit-support-block_4-cs

            // >> raddiagram-features-bring-into-view-auto-fit-support-block_5-cs
            this.diagram.AutoFit();
            // << raddiagram-features-bring-into-view-auto-fit-support-block_5-cs

            // >> raddiagram-features-bring-into-view-auto-fit-support-block_6-cs
            this.diagram.AutoFit(new Thickness(100));
            // << raddiagram-features-bring-into-view-auto-fit-support-block_6-cs
        }


    }
}