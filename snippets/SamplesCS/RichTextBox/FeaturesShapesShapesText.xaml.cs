using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.DrawingML;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesShapesShapesText : Window
    {
        public FeaturesShapesShapesText()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void FormatShapeText()
        {
            // >> radrichtextbox-features-shapes-shapes-text-block_1-cs

            RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
            editor.InsertShape(ShapeType.Cube, new Size(100, 100));

            ShapeInline shape = this.radRichTextBox.Document.EnumerateChildrenOfType<ShapeInline>().First();
            editor.AddShapeTextBox(shape);
            editor.ChangeShapeTextOutlineDash(shape, LineDashType.DashDot);
            editor.ChangeShapeTextOutlineFill(shape, new ShapeSolidFill(Colors.Chocolate));
            editor.ChangeShapeTextOutlineWidth(shape, 3);
            editor.ChangeShapeTextRotation(shape, Telerik.Windows.Documents.DrawingML.Model.TextRotation.Degrees90);

            // << radrichtextbox-features-shapes-shapes-text-block_1-cs
        }

    }
}