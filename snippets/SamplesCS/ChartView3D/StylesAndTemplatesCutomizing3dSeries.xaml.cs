using System.Windows;
using System.Windows.Media.Media3D;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using WpfApplication.SamplesCS.ChartView;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class StylesAndTemplatesCutomizing3dSeries : Window
    {
        public StylesAndTemplatesCutomizing3dSeries()
        {
            this.InitializeComponent();
        }




        class ModelA
        {

        }
        class ModelB
        {

        }
    }

    // >> radchartview3d-styles-and-templates-cutomizing-3d-series-example_4_implementing_material_selector-cs
    public class MyDefaultVisualMaterialSelector : MaterialSelector
    {
        public Material MaterialA { get; set; }
        public Material MaterialB { get; set; }

        public override Material SelectMaterial(object context)
        {
            if (context is ModelA)
            {
                return this.MaterialA;
            }
            else if (context is ModelB)
            {
                return this.MaterialB;
            }
            else
            {
                return base.SelectMaterial(context);
            }
        }
    }
    // << radchartview3d-styles-and-templates-cutomizing-3d-series-example_4_implementing_material_selector-cs

    // >> radchartview3d-styles-and-templates-cutomizing-3d-series-example_6_implementing_geometry_selector-cs
    public class MyDefaultGeometry3DSelector : Geometry3DSelector
    {
        public Geometry3D GeometryA { get; set; }
        public Geometry3D GeometryB { get; set; }

        public override Geometry3D SelectGeometry(object context)
        {
            if (context is ModelA)
            {
                return this.GeometryA;
            }
            else if (context is ModelB)
            {
                return this.GeometryB;
            }
            else
            {
                return base.SelectGeometry(context);
            }
        }
    }
    // << radchartview3d-styles-and-templates-cutomizing-3d-series-example_6_implementing_geometry_selector-cs

    public class DefaultVisualGeometrySelector : Geometry3DSelector
    {
        public Geometry3D GeometryA { get; set; }
        public Geometry3D GeometryB { get; set; }

        public override Geometry3D SelectGeometry(object context)
        {
            if (context is ModelA)
            {
                return this.GeometryA;
            }
            else if (context is ModelB)
            {
                return this.GeometryB;
            }
            else
            {
                return base.SelectGeometry(context);
            }
        }
    }
}