using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.DrawingML;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesShapesShapes : Window
    {
        public FeaturesShapesShapes()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertShape()
        {
        // >> radrichtextbox-features-shapes-shapes-block_1-cs

        RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
        editor.InsertShape(ShapeType.Heart, new Size(100, 100));
// << radrichtextbox-features-shapes-shapes-block_1-cs
        }

        private void GetShapes()
        {
// >> radrichtextbox-features-shapes-shapes-block_2-cs

    IEnumerable<ShapeInline> shapes = this.radRichTextBox.Document.EnumerateChildrenOfType<ShapeInline>();
        // << radrichtextbox-features-shapes-shapes-block_2-cs
        }

        private void FormatShape()
        {
        // >> radrichtextbox-features-shapes-shapes-block_3-cs

        RadDocumentEditor editor = new RadDocumentEditor(this.radRichTextBox.Document);
        editor.InsertShape(ShapeType.ArrowPentagon, new Size(100, 100));
    
    ShapeInline shape = this.radRichTextBox.Document.EnumerateChildrenOfType<ShapeInline>().First();
        editor.ChangeShapeOutlineDash(shape, LineDashType.DashDot);
    editor.ChangeShapeOutlineFill(shape, new ShapeSolidFill(Colors.Chocolate));
    editor.ChangeShapeOutlineWidth(shape, 3);
    editor.ChangeShapeRotateAngle(shape, 99);
// << radrichtextbox-features-shapes-shapes-block_3-cs
        }

        private void CreateShapeFills()
        {
// >> radrichtextbox-features-shapes-shapes-block_4-cs

    ShapeNoFill noFill = new ShapeNoFill();
        ShapeSolidFill solidFill = new ShapeSolidFill(Colors.Green);
        ShapePatternFill patternFill = new ShapePatternFill(Telerik.Windows.Documents.Model.DrawingML.PatternType.Cross, Colors.White, Colors.Green);
        ShapeGradientFill gradientFill = new ShapeGradientFill(new RadialGradientBrush(Colors.White, Colors.Green));
        // << radrichtextbox-features-shapes-shapes-block_4-cs
        }

        private void GetShapeBody()
        {
        // >> radrichtextbox-features-shapes-shapes-block_5-cs

        ShapeInline shape = new ShapeInline();
        RadDocument doc = shape.Body;
        // << radrichtextbox-features-shapes-shapes-block_5-cs
        }

    }
}