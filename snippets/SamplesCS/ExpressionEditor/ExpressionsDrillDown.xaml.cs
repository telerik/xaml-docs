using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsDrillDown : Window
    {
        public ExpressionsDrillDown()
        {
            this.InitializeComponent();
        }

        private void EnableDrillDown()
        {
            // >> radexpressioneditor-expressions-drill-down-example_2_enabling_drill_down_in_code_behind-cs
            this.radExpressionEditor.IsFieldsDrillDownEnabled = true;
            // << radexpressioneditor-expressions-drill-down-example_2_enabling_drill_down_in_code_behind-cs
        }
    }
}