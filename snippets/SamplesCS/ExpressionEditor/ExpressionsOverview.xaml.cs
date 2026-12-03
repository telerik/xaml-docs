using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Linq.Expressions;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsOverview : Window
    {
        public class Club
        {
        }

        public ExpressionsOverview()
        {
            this.InitializeComponent();
        }

        private void HandleExpression()
        {
            // >> radexpressioneditor-expressions-overview-block_1-cs
            var expr = (LambdaExpression)ExpressionEditor.Expression;
            if (expr != null)
            {
                var newBody = System.Linq.Expressions.Expression.Convert(expr.Body, typeof(int));
                var expr2 = System.Linq.Expressions.Expression.Lambda(newBody, expr.Parameters) as Expression<Func<Club, int>>;
                var func = expr2.Compile();
            }
            // << radexpressioneditor-expressions-overview-block_1-cs
        }
    }
}