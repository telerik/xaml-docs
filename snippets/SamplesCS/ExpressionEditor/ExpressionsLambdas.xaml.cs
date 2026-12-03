using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfApplication.SamplesCS.ExpressionEditor
{
    public partial class ExpressionsLambdas : Window
    {
        public class TaskItem
        {
            public List<object> SubTasks { get; set; } = new List<object>();
        }

        public class Employee
        {
            public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        }

        public ExpressionsLambdas()
        {
            this.InitializeComponent();
        }

        private void ShowNestedLambda()
        {
            Func<Employee, IEnumerable<TaskItem>> nestedLambda =
        // >> radexpressioneditor-expressions-lambdas-block_1-cs

        item => item.Tasks.Where(param0 => param0.SubTasks.Count > 2)
        // << radexpressioneditor-expressions-lambdas-block_1-cs
            ;
        }
    }
}