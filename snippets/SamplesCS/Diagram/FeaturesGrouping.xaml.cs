using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Diagrams.Core;
using System;
using System.Linq;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesGrouping : Window
    {
        public FeaturesGrouping()
        {
            this.InitializeComponent();
            // >> raddiagram-features-grouping-block_3-cs
            this.diagram.Group("123", this.diagram.Shapes[1], this.diagram.Shapes[2], this.diagram.Shapes[3]);
            this.diagram.Group("345", this.diagram.Shapes[3], this.diagram.Shapes[4], this.diagram.Shapes[5]);
            // << raddiagram-features-grouping-block_3-cs

            // >> raddiagram-features-grouping-block_4-cs
            this.diagram.Group("123", this.diagram.Shapes[1], this.diagram.Shapes[2], this.diagram.Shapes[3]);
            this.diagram.Group("123", this.diagram.Shapes[3], this.diagram.Shapes[4], this.diagram.Shapes[5]);
            // << raddiagram-features-grouping-block_4-cs

            // >> raddiagram-features-grouping-how_to_create_subgroups-cs
            var groupA = this.diagram.Group("1-2", this.diagram.Shapes[1], this.diagram.Shapes[2]);
            var groupB = this.diagram.Group("3-4", this.diagram.Shapes[3], this.diagram.Shapes[4]);
            var parentGroup = this.diagram.Group("1-2-3-4", groupA, groupB);
            // << raddiagram-features-grouping-how_to_create_subgroups-cs

            // >> raddiagram-features-grouping-how_to_create_subgroups-cs
            this.diagram.Group("1-2-3-4", this.diagram.Shapes[1], this.diagram.Shapes[2], this.diagram.Shapes[3], this.diagram.Shapes[4]);
            this.diagram.Group("1-2", this.diagram.Shapes[1], this.diagram.Shapes[2]);
            // << raddiagram-features-grouping-how_to_create_subgroups-cs

            // >> raddiagram-features-grouping-ungrouping-cs
            this.diagram.Ungroup(groupA, groupB);
            this.diagram.Ungroup(this.diagram.Groups.ToArray());
            // << raddiagram-features-grouping-ungrouping-cs
        }
        Random random;
        // >> raddiagram-features-grouping-block_1-cs
        private void RadButton_Click_1(object sender, RoutedEventArgs e)
        {
            for (int i = 1; i < 21; i++)
            {
                RadDiagramShape shape = new RadDiagramShape() { Width = 30, Height = 30, Content = i };
                shape.Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.EllipseShape);
                shape.Position = new Point(random.Next(0, 900), random.Next(0, 200));
                this.diagram.Items.Add(shape);
            }
        }
        // << raddiagram-features-grouping-block_1-cs

        // >> raddiagram-features-grouping-block_2-cs
        private void RadButton_Click_3(object sender, RoutedEventArgs e)
        {
            IShape[] evenShapes = this.diagram.Shapes.Where(x => int.Parse(x.Content.ToString()) % 2 == 0).ToArray<IShape>();
            IShape[] oddShapes = this.diagram.Shapes.Where(x => int.Parse(x.Content.ToString()) % 2 == 1).ToArray<IShape>();
            this.diagram.Group("Even", evenShapes);
            this.diagram.Group("Odd", oddShapes);
        }
        // << raddiagram-features-grouping-block_2-cs


    }
}