using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesZooming : Window
    {
        RadSyntaxEditor syntaxEditor = new RadSyntaxEditor();
        public FeaturesZooming()
        {
            this.InitializeComponent();

            // >> radsyntaxeditor-features-zooming-block_2-cs
            this.syntaxEditor.ZoomIn();
            this.syntaxEditor.ZoomOut();
            // << radsyntaxeditor-features-zooming-block_2-cs

            // >> radsyntaxeditor-features-zooming-block_3-cs

            this.syntaxEditor.ZoomTo(2);
            // << radsyntaxeditor-features-zooming-block_3-cs
        }



    }
}