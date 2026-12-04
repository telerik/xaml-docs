using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.SyntaxEditor.UI.Layers;
using Telerik.Windows.SyntaxEditor.Core.Tagging;
using Telerik.Windows.Controls.SyntaxEditor.UI;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Linq;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesLayers : Window
    {
        RadSyntaxEditor syntaxEditor;
        public FeaturesLayers()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-layers-block_3-cs

            this.syntaxEditor.UILayersBuilder = new CustomUILayersBuilder();
            // << radsyntaxeditor-features-layers-block_3-cs
        }

        // >> radsyntaxeditor-features-layers-block_1-cs

        public class HighlightOnMouseOverUILayer : LineBasedUILayer<ClassificationTag>
        {
            public override string Name
            {
                get
                {
                    return "UnderlineOnMouseOver";
                }
            }

            public HighlightOnMouseOverUILayer()
            {
            }

            protected override FrameworkElement GetLinePartUIElement(ClassificationTag tag, Telerik.Windows.SyntaxEditor.Core.Text.Span span, UIUpdateContext updateContext)
            {
                if (tag.ClassificationType != ClassificationTypes.Keyword)
                {
                    return null;
                }

                Rect rect = updateContext.Editor.GetLinePartBoundingRectangle(span);
                Rectangle rectangle = this.GetElementFromPool<Rectangle>();

                rectangle.Width = rect.Width;
                rectangle.Height = rect.Height;
                rectangle.Fill = new SolidColorBrush(Colors.Transparent);

                rectangle.MouseMove += this.Rectangle_MouseMove;
                return rectangle;
            }

            private void Rectangle_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
            {
                Rectangle rectangle = (Rectangle)sender;
                rectangle.Fill = new SolidColorBrush(Color.FromArgb(100, 255, 0, 0));
            }

            protected override void ResetPooledElementProperties(object element)
            {
                Rectangle rectangle = (Rectangle)element;
                rectangle.ClearValue(Rectangle.FillProperty);
                rectangle.MouseMove -= this.Rectangle_MouseMove;
            }
        }
        // << radsyntaxeditor-features-layers-block_1-cs

        // >> radsyntaxeditor-features-layers-block_2-cs

        public class CustomUILayersBuilder : UILayersBuilder
        {
            private HighlightOnMouseOverUILayer customLayer;
            public override void BuildUILayers(UILayerStack uiLayers)
            {
                base.BuildUILayers(uiLayers);

                customLayer = new HighlightOnMouseOverUILayer();
                uiLayers.AddLast(customLayer);
            }

            public void ClearCustomLayer()
            {
                foreach (Rectangle item in this.customLayer.Container.Children.OfType<Rectangle>())
                {
                    item.Fill = Brushes.Transparent;
                }
            }
        }
        // << radsyntaxeditor-features-layers-block_2-cs



    }
}