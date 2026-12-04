using System;
using System.Linq.Expressions;
using System.Windows;
using Telerik.Windows.Data;
using Employee = WpfApplication.SamplesCS.ExpressionEditor.GettingStarted.Employee;

namespace RadExpressionEditor_WPF
{
    public class MyViewModel
    {
    }

    public partial class MainPage : Window
    {
        public MainPage()
        {
            this.InitializeComponent();
        }

        // >> radexpressioneditor-getting-started-example_5-cs
        private FilterDescriptor<Employee> genericFilterDescriptor = new FilterDescriptor<Employee>();
        private void ExpressionEditor_ExpressionChanged(object sender, Telerik.Windows.RadRoutedEventArgs e)
        {
            if (this.ExpressionEditor.Expression != null && this.ExpressionEditor.Expression.GetType() == typeof(Expression<Func<Employee, bool>>))
            {
                this.genericFilterDescriptor.FilteringExpression = (Expression<Func<Employee, bool>>)this.ExpressionEditor.Expression;
                if (!this.GridView.FilterDescriptors.Contains(this.genericFilterDescriptor))
                {
                    this.GridView.FilterDescriptors.Add(this.genericFilterDescriptor);
                }
            }
            else if (this.ExpressionEditor.Expression == null)
            {
                if (this.GridView.FilterDescriptors.Contains(this.genericFilterDescriptor))
                {
                    this.GridView.FilterDescriptors.Remove(this.genericFilterDescriptor);
                }
            }
        }
        // << radexpressioneditor-getting-started-example_5-cs
    }
}
