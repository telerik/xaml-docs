using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using System.Linq.Expressions;
using Telerik.Expressions;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsExpressionParser : Window
    {
        private RadExpressionParser expressionParser = new RadExpressionParser();
        private string expression = string.Empty;
        private RadGridView ProductsGridView = new RadGridView();

        public ExpressionsExpressionParser()
        {
            this.InitializeComponent();
        }

        private void UseParseMethod()
        {
            // >> radexpressioneditor-expressions-expression-parser-example_1_using_the_parse_method-cs
            try
            {
                var lambdaExpression = expressionParser.Parse(expression);
                var result = lambdaExpression.Compile().DynamicInvoke().ToString();
            }
            catch (ExpressionParserException ex)
            {
                var errorMessages = string.Join("\n", ex.Errors.Select(er => er.Message));
            }
            // << radexpressioneditor-expressions-expression-parser-example_1_using_the_parse_method-cs
        }

        private void UseTryParseMethod()
        {
            // >> radexpressioneditor-expressions-expression-parser-example_2_using_the_tryparse_method-cs
            LambdaExpression lambdaExpression;
            var isExpressionValid = expressionParser.TryParse(expression, out lambdaExpression);
            if (isExpressionValid)
            {
                var result = lambdaExpression.Compile().DynamicInvoke().ToString();
            }
            else
            {
                // display an error message
            }
            // << radexpressioneditor-expressions-expression-parser-example_2_using_the_tryparse_method-cs
        }

        private void SetItemProperty()
        {
            // >> radexpressioneditor-expressions-expression-parser-example_3_setting_the_item_property-cs
            this.expressionParser.Item = this.ProductsGridView.SelectedItem;
            // << radexpressioneditor-expressions-expression-parser-example_3_setting_the_item_property-cs
        }

        private void PassItemAsParameter()
        {
            // >> radexpressioneditor-expressions-expression-parser-example_4_passing_the_item_as_a_parameter_of_the_expression-cs
            var lambdaExpression = this.expressionParser.Parse(expression);
            string result;
            if (lambdaExpression.Parameters.Count == 1)
            {
                result = lambdaExpression.Compile().DynamicInvoke(this.expressionParser.Item).ToString();
            }
            else
            {
                result = lambdaExpression.Compile().DynamicInvoke().ToString();
            }
            // << radexpressioneditor-expressions-expression-parser-example_4_passing_the_item_as_a_parameter_of_the_expression-cs
        }
    }
}