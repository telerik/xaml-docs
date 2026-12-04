using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsTextFunctions : Window
    {
        public ExpressionsTextFunctions()
        {
            this.InitializeComponent();
        }

        private void SetExpressionText()
        {
            // >> radexpressioneditor-expressions-text-functions-example_1_creating_the_expression_in_code_behind-cs
            this.ExpressionEditor.ExpressionText = @"Name.EndsWith(""l"")";
            // << radexpressioneditor-expressions-text-functions-example_1_creating_the_expression_in_code_behind-cs
        }
    }
}